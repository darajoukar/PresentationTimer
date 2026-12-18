using System.Collections.Generic;

// The advanced settings as a list of fields, shared by the settings dialog and the web page.
public class Field
{
    public string Kind;   // heading, help, number, choice, check, color, font, hotkey
    public string Label;
    public string Key;
    public float Min, Max;
    public int Decimals;
    public string[] Values, Texts;
}

public class SettingsPage
{
    public string Title;
    public readonly List<Field> Fields = new List<Field>();

    public SettingsPage(string title) { Title = title; }

    private SettingsPage Add(string kind, string label, string key)
    {
        Field field = new Field();
        field.Kind = kind;
        field.Label = label;
        field.Key = key;
        Fields.Add(field);
        return this;
    }

    public SettingsPage Heading(string label) { return Add("heading", label, null); }
    public SettingsPage Help(string label) { return Add("help", label, null); }
    public SettingsPage Check(string label, string key) { return Add("check", label, key); }
    public SettingsPage Color(string label, string key) { return Add("color", label, key); }
    public SettingsPage Font(string label, string key) { return Add("font", label, key); }
    public SettingsPage HotKey(string label, string key) { return Add("hotkey", label, key); }

    public SettingsPage Number(string label, string key, float min, float max, int decimals)
    {
        Add("number", label, key);
        Field field = Fields[Fields.Count - 1];
        field.Min = min;
        field.Max = max;
        field.Decimals = decimals;
        return this;
    }

    public SettingsPage Choice(string label, string key, string[] values, string[] texts)
    {
        Add("choice", label, key);
        Fields[Fields.Count - 1].Values = values;
        Fields[Fields.Count - 1].Texts = texts;
        return this;
    }
}

public static class SettingsSchema
{
    // Appearance, progress bar, warnings and hotkeys; the web control tab exists only in the dialog.
    public static SettingsPage[] Pages()
    {
        SettingsPage look = new SettingsPage(Strings.TabAppearance)
            .Heading(Strings.HeadingBox)
            .Number(Strings.BoxSize, "size", 2, 40, 1)
            .Number(Strings.BoxRatio, "ratio", 1, 6, 1)
            .Number(Strings.MarginX, "margin_x", 0, 500, 0)
            .Number(Strings.MarginY, "margin_y", 0, 500, 0)
            .Number(Strings.Radius, "radius", 0, 50, 0)
            .Number(Strings.BorderWidth, "border", 0, 20, 0)
            .Color(Strings.BorderColor, "border_color")
            .Number(Strings.OpacityLabel, "opacity", 20, 100, 0)
            .Heading(Strings.HeadingDim)
            .Check(Strings.DimOn, "dim_on")
            .Number(Strings.DimLabel, "dim", 0, 100, 0)
            .Help(Strings.DimHelp)
            .Heading(Strings.HeadingText)
            .Font(Strings.FontLabel, "font")
            .Check(Strings.Bold, "bold")
            .Number(Strings.TextSize, "text", 20, 95, 0)
            .Choice(Strings.FormatLabel, "format", new[] { "mmss", "hmmss", "m" }, Strings.Formats)
            .Heading(Strings.HeadingScreen);
        List<string> values = new List<string> { "auto", "primary" };
        List<string> texts = new List<string> { Strings.MonitorAuto, Strings.MonitorPrimary };
        // Numbered as Windows numbers the presentation computer's monitors, which the control computer cannot see.
        for (int i = 1; i <= 3; i++)
        {
            values.Add(i.ToString());
            texts.Add(Strings.MonitorNumber(i));
        }
        look.Choice(Strings.MonitorLabel, "monitor", values.ToArray(), texts.ToArray())
            .Heading(Strings.LevelNormal)
            .Color(Strings.TextColor, "normal_fg")
            .Color(Strings.BackColorLabel, "normal_bg");

        SettingsPage stages = new SettingsPage(Strings.TabStages);
        for (int i = 1; i <= Settings.StageCount; i++)
        {
            string name = "stage" + i;
            stages.Heading(Strings.Warning(i))
                .Check(Strings.StageOn, name + "_on")
                .Number(Strings.StageAt, name + "_at", 0.1f, 180, 1)
                .Choice(Strings.StageUnit, name + "_unit", new[] { "min", "percent" }, Strings.Units);
            Pulse(stages, name);
        }
        Pulse(stages.Heading(Strings.LevelOvertime), "overtime");

        SettingsPage bar = new SettingsPage(Strings.TabBar)
            .Help(Strings.BarHelp)
            .Choice(Strings.DisplayLabel, "display", new[] { "box", "bar", "both" }, Strings.Displays)
            .Choice(Strings.BarEdge, "bar_edge", new[] { "top", "bottom", "left", "right" }, Strings.Edges)
            .Number(Strings.BarSize, "bar_size", 0.3f, 5, 1)
            .Number(Strings.BarLength, "bar_length", 20, 100, 0)
            .Heading(Strings.BarColors);
        string[] levels = LevelNames();
        for (int i = 0; i < levels.Length; i++) bar.Color(levels[i], "bar_" + Settings.LevelKey(i));
        bar.Color(Strings.BarTrack, "bar_track");

        SettingsPage keys = new SettingsPage(Strings.TabHotKeys).Help(Strings.HotKeyHelp);
        for (int i = 0; i < Settings.HotKeyActions.Length; i++)
            keys.HotKey(Strings.HotKeyNames[i], "key_" + Settings.HotKeyActions[i]);

        return new[] { look, bar, stages, keys };
    }

    private static void Pulse(SettingsPage page, string name)
    {
        page.Color(Strings.TextColor, name + "_fg")
            .Color(Strings.BackColorLabel, name + "_bg")
            .Choice(Strings.PulseLabel, name + "_pulse", new[] { "none", "blink", "fade" }, Strings.Pulses)
            .Number(Strings.PulseSpeed, name + "_speed", 0.2f, 3f, 1)
            .Number(Strings.PulseFor, name + "_for", 0, 3600, 0);
    }

    // The preview's levels, in GetStage order.
    public static string[] LevelNames()
    {
        List<string> names = new List<string> { Strings.LevelNormal };
        for (int i = 1; i <= Settings.StageCount; i++) names.Add(Strings.Warning(i));
        names.Add(Strings.LevelOvertime);
        return names.ToArray();
    }
}
