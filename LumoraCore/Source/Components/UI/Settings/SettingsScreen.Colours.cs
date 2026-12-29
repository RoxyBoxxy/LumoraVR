// Copyright (c) 2026 LUMORAVR LTD. All rights reserved.
// Licensed under the LumoraVR Source Available License. See LICENSE in the project root.

using Helio.UI.Listing;
using Lumora.Core.Localization;

namespace Lumora.Core.Components.UI;

public sealed partial class SettingsScreen
{
    private void BuildAccessibilityColours()
    {
        const string path = AccessibilityColourPath;
        _entries.Add(path, new ListingDropdown("colourvision", "Settings.Accessibility.Colour.Mode".AsLocale("Colour Blind Mode"))
        {
            Options = new[]
            {
                "Settings.Accessibility.Colour.Off".AsLocale("Off").Resolve(),
                "Settings.Accessibility.Colour.Protanopia".AsLocale("Protanopia (red)").Resolve(),
                "Settings.Accessibility.Colour.Deuteranopia".AsLocale("Deuteranopia (green)").Resolve(),
                "Settings.Accessibility.Colour.Tritanopia".AsLocale("Tritanopia (blue)").Resolve(),
                "Settings.Accessibility.Colour.Greyscale".AsLocale("Greyscale").Resolve(),
            },
            Read = () => (int)EngineSettings.ColourVision,
            Write = index => EngineSettings.ColourVision = (EngineSettings.ColourVisionMode)index,
            DetailText = "Settings.Accessibility.Colour.ModeHint".AsLocale("Shift similar colours apart. Choose the mode and strength that make details easiest to see."),
        });
        Slider(path, "colourstrength", "Settings.Accessibility.Colour.ColourStrength".AsLocale("Filter Strength"), SettingsCatalog.ColourStrength,
            () => EngineSettings.ColourStrength, v => EngineSettings.ColourStrength = v, v => $"{v * 100f:0}%");

        Header(path, "Tone", "Settings.Accessibility.Colour.Tone".AsLocale("Brightness & Contrast"));
        Slider(path, "colourbrightness", "Settings.Accessibility.Colour.ColourBrightness".AsLocale("Brightness"), SettingsCatalog.ColourBrightness,
            () => EngineSettings.ColourBrightness, v => EngineSettings.ColourBrightness = v, v => $"{v * 100f:0}%");
        Slider(path, "colourcontrast", "Settings.Accessibility.Colour.ColourContrast".AsLocale("Contrast"), SettingsCatalog.ColourContrast,
            () => EngineSettings.ColourContrast, v => EngineSettings.ColourContrast = v, v => $"{v * 100f:0}%");
        Slider(path, "coloursaturation", "Settings.Accessibility.Colour.ColourSaturation".AsLocale("Saturation"), SettingsCatalog.ColourSaturation,
            () => EngineSettings.ColourSaturation, v => EngineSettings.ColourSaturation = v, v => $"{v * 100f:0}%");
        Slider(path, "colourgamma", "Settings.Accessibility.Colour.ColourGamma".AsLocale("Gamma"), SettingsCatalog.ColourGamma,
            () => EngineSettings.ColourGamma, v => EngineSettings.ColourGamma = v, v => $"{v:0.00}");

        Header(path, "Channels", "Settings.Accessibility.Colour.Channels".AsLocale("Colour Balance"));
        Slider(path, "colourwarmth", "Settings.Accessibility.Colour.ColourWarmth".AsLocale("Warmth"), SettingsCatalog.ColourWarmth,
            () => EngineSettings.ColourWarmth, v => EngineSettings.ColourWarmth = v, v => $"{v * 100f:+0;-0;0}%");
        Slider(path, "colourhue", "Settings.Accessibility.Colour.ColourHue".AsLocale("Hue"), SettingsCatalog.ColourHue,
            () => EngineSettings.ColourHue, v => EngineSettings.ColourHue = v, v => $"{v:0}°");
        Slider(path, "redgain", "Settings.Accessibility.Colour.RedGain".AsLocale("Red"), SettingsCatalog.RedGain,
            () => EngineSettings.RedGain, v => EngineSettings.RedGain = v, v => $"{v * 100f:0}%");
        Slider(path, "greengain", "Settings.Accessibility.Colour.GreenGain".AsLocale("Green"), SettingsCatalog.GreenGain,
            () => EngineSettings.GreenGain, v => EngineSettings.GreenGain = v, v => $"{v * 100f:0}%");
        Slider(path, "bluegain", "Settings.Accessibility.Colour.BlueGain".AsLocale("Blue"), SettingsCatalog.BlueGain,
            () => EngineSettings.BlueGain, v => EngineSettings.BlueGain = v, v => $"{v * 100f:0}%");

        _entries.Add(path, new ListingAction("resetcolours", "Settings.Accessibility.Colour.Reset".AsLocale("Reset Colour Settings"))
        {
            ButtonLabel = "Settings.Accessibility.Colour.ResetButton".AsLocale("Reset"),
            DetailText = "Settings.Accessibility.Colour.ResetHint".AsLocale("Restore the original colours without changing other accessibility settings"),
            Invoke = EngineSettings.ResetAccessibilityColours,
        });
    }
}
