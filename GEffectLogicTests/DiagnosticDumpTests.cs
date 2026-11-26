// GEffectsLogic
// Copyright (C) 2026 AMPW
//
// This program is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
//
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY, without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
//
// You should have received a copy of the GNU General Public License
// along with this program.  If not, see <http://www.gnu.org/licenses/>.

using System.Globalization;
using System.Reflection;
using GEffectsLogic;

namespace GEffectLogicTests;

[Collection("Global logger")]
public class DiagnosticDumpTests
{
    [Fact]
    public void DiagnosticDumpIncludesUpdatedInputsAndPhysiologicalState()
    {
        var instance = new GEffectsLogicInstance();
        var initialBloodHead = instance.PhysModel.BloodHead;

        instance.Update(0.5, 3.0, -0.75, 5.0);

        var dump = instance.CreateDiagnosticDump();
        Assert.Contains("Time=0.5", dump, StringComparison.Ordinal);
        Assert.Contains("LastGx=3", dump, StringComparison.Ordinal);
        Assert.Contains("LastGy=-0.75", dump, StringComparison.Ordinal);
        Assert.Contains("LastGz=5", dump, StringComparison.Ordinal);
        Assert.Contains("bloodHead=", dump, StringComparison.Ordinal);
        Assert.Contains("bloodO2Head=", dump, StringComparison.Ordinal);
        Assert.Contains("consciousnessLevel=", dump, StringComparison.Ordinal);
        Assert.NotEqual(initialBloodHead, instance.PhysModel.BloodHead);
    }

    [Fact]
    public void DiagnosticDumpIncludesEveryModelChannelAndSelectedSettings()
    {
        var settings = LogicSettings.Default with
        {
            RestingBloodHead = 0.23,
            RestingBloodCore = 0.32,
            RestingBloodLower = 0.45,
            BrainO2Floor = 0.21
        };
        var instance = new GEffectsLogicInstance(settings: settings);
        var dump = instance.CreateDiagnosticDump();

        Assert.Contains("Settings", dump, StringComparison.Ordinal);
        Assert.Contains("PhysiologicalState", dump, StringComparison.Ordinal);
        Assert.Contains("RestingBloodHead=0.23", dump, StringComparison.Ordinal);
        Assert.Contains("BrainO2Floor=0.21", dump, StringComparison.Ordinal);
        Assert.Contains("bloodHead=0.23", dump, StringComparison.Ordinal);
        Assert.Contains("oxygenExchangeReduction=", dump, StringComparison.Ordinal);
        Assert.Contains("gyNeckFatigueDeathAccumulatedTime=", dump, StringComparison.Ordinal);
        Assert.Contains("isDead=False", dump, StringComparison.Ordinal);
        Assert.Contains("isUnconscious=False", dump, StringComparison.Ordinal);

        foreach (var property in typeof(LogicSettings).GetProperties(BindingFlags.Public | BindingFlags.Instance))
            Assert.Contains($"{property.Name}=", dump, StringComparison.Ordinal);
    }

    [Fact]
    public void DiagnosticDumpUsesInvariantNumericFormatting()
    {
        var originalCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
            var instance = new GEffectsLogicInstance(settings: LogicSettings.Default with { RestingBloodHead = 0.23 });
            instance.Update(0.25, 0.5, 0.75, 1.25);

            var dump = instance.CreateDiagnosticDump();
            Assert.Contains("RestingBloodHead=0.23", dump, StringComparison.Ordinal);
            Assert.Contains("LastGx=0.5", dump, StringComparison.Ordinal);
            Assert.DoesNotContain("RestingBloodHead=0,23", dump, StringComparison.Ordinal);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }
}
