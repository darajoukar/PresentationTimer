using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

// settings.ini next to the exe: key=value lines, shared by the timer and the control window.
// The file may be edited by hand, so every value is checked and a bad one falls back to its default.
public class Settings
{
    public const int StageCount = 3;

    public static readonly string[] HotKeyActions = { "5min", "10min", "15min", "start", "reset", "corner", "hide", "quit", "plus", "minus" };

    // Defaults reproduce version 1 exactly.
    private static readonly string[,] DefaultValues =
    {
        { "size", "7" }, { "ratio", "2.5" }, { "margin_x", "25" }, { "margin_y", "25" },
        { "radius", "0" }, { "border", "0" }, { "border_color", "#FFFFFF" }, { "opacity", "85" }, { "dim_on", "0" }, { "dim", "25" },
        { "font", "Segoe UI Semibold" }, { "bold", "0" }, { "text", "68" }, { "format", "mmss" }, { "monitor", "auto" },
        { "normal_fg", "#FFFFFF" }, { "normal_bg", "#000000" },
        { "stage1_on", "1" }, { "stage1_at", "1" }, { "stage1_unit", "min" }, { "stage1_fg", "#000000" }, { "stage1_bg", "#FFFFFF" },
        { "stage1_pulse", "none" }, { "stage1_speed", "1" }, { "stage1_for", "0" },
        { "stage2_on", "0" }, { "stage2_at", "5" }, { "stage2_unit", "min" }, { "stage2_fg", "#000000" }, { "stage2_bg", "#FFD400" },
        { "stage2_pulse", "none" }, { "stage2_speed", "1" }, { "stage2_for", "0" },
        { "stage3_on", "0" }, { "stage3_at", "2" }, { "stage3_unit", "min" }, { "stage3_fg", "#FFFFFF" }, { "stage3_bg", "#E07000" },
        { "stage3_pulse", "none" }, { "stage3_speed", "1" }, { "stage3_for", "0" },
        { "overtime_fg", "#FFFFFF" }, { "overtime_bg", "#C80000" }, { "overtime_pulse", "none" }, { "overtime_speed", "1" }, { "overtime_for", "0" },
        { "key_5min", "Ctrl+Alt+1" }, { "key_10min", "Ctrl+Alt+2" }, { "key_15min", "Ctrl+Alt+3" }, { "key_start", "Ctrl+Alt+S" },
        { "key_reset", "Ctrl+Alt+R" }, { "key_corner", "Ctrl+Alt+C" }, { "key_hide", "Ctrl+Alt+H" }, { "key_quit", "Ctrl+Alt+Q" },
        { "key_plus", "Ctrl+Alt+Up" }, { "key_minus", "Ctrl+Alt+Down" },
        { "display", "box" }, { "bar_edge", "bottom" }, { "bar_size", "1" }, { "bar_length", "100" }, { "bar_track", "#404040" },
        { "bar_normal", "#2E9BE6" }, { "bar_stage1", "#FF8C00" }, { "bar_stage2", "#FFD400" }, { "bar_stage3", "#FFB000" }, { "bar_overtime", "#E00000" },
        { "web", "0" }, { "web_port", "8080" }, { "web_key", "" },
    };

    private readonly Dictionary<string, string> _values = new Dictionary<string, string>();

    public static string FilePath { get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.ini"); } }

    public static string Default(string key)
    {
        for (int i = 0; i < DefaultValues.GetLength(0); i++)
            if (DefaultValues[i, 0] == key) return DefaultValues[i, 1];
        return null;
    }

    // A long random key for the web page's address: about 95 bits, letters and digits only.
    public static string NewWebKey()
    {
        const string letters = "abcdefghijkmnpqrstuvwxyz23456789";
        byte[] random = new byte[19];
        using (System.Security.Cryptography.RandomNumberGenerator generator = System.Security.Cryptography.RandomNumberGenerator.Create())
            generator.GetBytes(random);
        StringBuilder key = new StringBuilder();
        foreach (byte b in random) key.Append(letters[b % letters.Length]);
        return key.ToString();
    }

    public static Settings Parse(IEnumerable<string> lines)
    {
        Settings settings = new Settings();
        foreach (string line in lines)
        {
            int equals = line.IndexOf('=');
            if (equals > 0) settings._values[line.Substring(0, equals).Trim()] = line.Substring(equals + 1).Trim();
        }
        return settings;
    }

    // A missing or unreadable file gives the defaults.
    public static Settings Load()
    {
        try { return Parse(File.ReadAllLines(FilePath)); }
        catch (Exception ex) { if (!(ex is IOException || ex is UnauthorizedAccessException)) throw; return new Settings(); }
    }

    public static DateTime FileTime()
    {
        try { return File.GetLastWriteTimeUtc(FilePath); }
        catch (Exception ex) { if (!(ex is IOException || ex is UnauthorizedAccessException)) throw; return DateTime.MinValue; }
    }

    // Written whole and then swapped in, so the timer never reads half a file. Throws IOException on failure.
    public void Save()
    {
        string temp = FilePath + ".tmp";
        File.WriteAllLines(temp, ToLines(), new UTF8Encoding(false));
        if (File.Exists(FilePath)) File.Replace(temp, FilePath, null);
        else File.Move(temp, FilePath);
    }

    public string[] ToLines()
    {
        List<string> lines = new List<string>();
        foreach (KeyValuePair<string, string> pair in _values) lines.Add(pair.Key + "=" + pair.Value);
        return lines.ToArray();
    }

    public Settings Copy() { return Parse(ToLines()); }

    // Clears the look, the warnings and the hotkeys; the language and web access are not part of the look.
    public void ResetToDefaults()
    {
        Dictionary<string, string> kept = new Dictionary<string, string>();
        foreach (string key in new[] { "language", "web", "web_port", "web_key" })
            if (_values.ContainsKey(key)) kept[key] = _values[key];
        _values.Clear();
        foreach (KeyValuePair<string, string> pair in kept) _values[pair.Key] = pair.Value;
    }

    public string Get(string key)
    {
        string value;
        return _values.TryGetValue(key, out value) && value.Length > 0 ? value : Default(key);
    }

    // A removed hotkey is stored as "none": an empty value would mean the default.
    public void Set(string key, string value) { _values[key] = value.Length == 0 && key.StartsWith("key_", StringComparison.Ordinal) ? "none" : value; }
    public void Set(string key, float value) { _values[key] = value.ToString("0.##", CultureInfo.InvariantCulture); }
    public void Set(string key, bool value) { _values[key] = value ? "1" : "0"; }
    public void Set(string key, System.Drawing.Color value) { _values[key] = string.Format("#{0:X2}{1:X2}{2:X2}", value.R, value.G, value.B); }

    public float Number(string key, float min, float max)
    {
        float value;
        if (float.TryParse(Get(key), NumberStyles.Float, CultureInfo.InvariantCulture, out value) && value >= min && value <= max) return value;
        return float.Parse(Default(key), CultureInfo.InvariantCulture);
    }

    public bool Flag(string key) { return Get(key) == "1"; }

    public string Choice(string key, params string[] allowed)
    {
        string value = Get(key);
        return Array.IndexOf(allowed, value) >= 0 ? value : Default(key);
    }

    public Color Color(string key)
    {
        string value = Get(key);
        if (value.Length == 7 && value[0] == '#')
        {
            int rgb;
            if (int.TryParse(value.Substring(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out rgb))
                return System.Drawing.Color.FromArgb(255, (rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255);
        }
        return ColorTranslator.FromHtml(Default(key));
    }

    // Typed views used by the timer and the preview.
    public float SizePercent { get { return Number("size", 2, 40); } }
    public float Ratio { get { return Number("ratio", 1, 6); } }
    public float MarginX { get { return Number("margin_x", 0, 500); } }
    public float MarginY { get { return Number("margin_y", 0, 500); } }
    public float Radius { get { return Number("radius", 0, 50); } }
    public float Border { get { return Number("border", 0, 20); } }
    public float Opacity { get { return Number("opacity", 20, 100) / 100f; } }
    public bool DimOn { get { return Flag("dim_on"); } }
    public float Dim { get { return Number("dim", 0, 100) / 100f; } }
    public float TextPercent { get { return Number("text", 20, 95); } }
    public string Format { get { return Choice("format", "mmss", "hmmss", "m"); } }
    public string Monitor { get { return Get("monitor"); } }

    public bool ShowsBar { get { return Choice("display", "box", "bar", "both") != "box"; } }
    public bool ShowsBox { get { return Choice("display", "box", "bar", "both") != "bar"; } }
    public string BarEdge { get { return Choice("bar_edge", "top", "bottom", "left", "right"); } }
    public bool BarUpright { get { return BarEdge == "left" || BarEdge == "right"; } }
    public float BarSize { get { return Number("bar_size", 0.3f, 5); } }
    public float BarLength { get { return Number("bar_length", 20, 100); } }
    public Color BarColor(int level) { return Color("bar_" + LevelKey(level)); }

    // 1..StageCount are warnings, 0 is normal, StageCount + 1 is overtime.
    public static string LevelKey(int level) { return level == 0 ? "normal" : level > StageCount ? "overtime" : "stage" + level; }

    public Stage GetStage(int index)
    {
        Stage stage = new Stage();
        string name = LevelKey(index);
        stage.Enabled = index == 0 || index > StageCount || Flag(name + "_on");
        stage.Fore = Color(name + "_fg");
        stage.Back = Color(name + "_bg");
        if (index == 0) return stage;
        stage.Pulse = Choice(name + "_pulse", "none", "blink", "fade");
        stage.Speed = Number(name + "_speed", 0.2f, 3f); // at most 3 flashes a second
        stage.PulseForMs = (long)(Number(name + "_for", 0, 3600) * 1000);
        if (index <= StageCount)
        {
            stage.At = Number(name + "_at", 0.1f, 180);
            stage.Percent = Choice(name + "_unit", "min", "percent") == "percent";
        }
        return stage;
    }

    public static Keys ParseHotKey(string text)
    {
        if (string.IsNullOrEmpty(text)) return Keys.None;
        Keys result = Keys.None;
        foreach (string raw in text.Split('+'))
        {
            string part = raw.Trim();
            if (part.Equals("Ctrl", StringComparison.OrdinalIgnoreCase)) result |= Keys.Control;
            else if (part.Equals("Alt", StringComparison.OrdinalIgnoreCase)) result |= Keys.Alt;
            else if (part.Equals("Shift", StringComparison.OrdinalIgnoreCase)) result |= Keys.Shift;
            else if (part.Length == 1 && char.IsDigit(part[0])) result |= Keys.D0 + (part[0] - '0');
            else
            {
                Keys key;
                if (!Enum.TryParse(part, true, out key) || (key & Keys.Modifiers) != 0) return Keys.None;
                if (key == Keys.ControlKey || key == Keys.ShiftKey || key == Keys.Menu || key == Keys.LWin || key == Keys.RWin) return Keys.None;
                result |= key;
            }
        }
        // A global hotkey without Ctrl or Alt would swallow normal typing.
        return (result & (Keys.Control | Keys.Alt)) == 0 || (result & Keys.KeyCode) == Keys.None ? Keys.None : result;
    }

    public static string FormatHotKey(Keys keys)
    {
        if (keys == Keys.None) return "";
        Keys code = keys & Keys.KeyCode;
        string name = code >= Keys.D0 && code <= Keys.D9 ? ((int)(code - Keys.D0)).ToString() : code.ToString();
        return ((keys & Keys.Control) != 0 ? "Ctrl+" : "") + ((keys & Keys.Alt) != 0 ? "Alt+" : "") + ((keys & Keys.Shift) != 0 ? "Shift+" : "") + name;
    }

    public Keys HotKey(string action) { return ParseHotKey(Get("key_" + action)); }

    // Two actions on one key would leave one of them dead: returns that key, or null.
    public string DuplicateHotKey()
    {
        HashSet<string> keys = new HashSet<string>();
        foreach (string action in HotKeyActions)
        {
            string key = FormatHotKey(HotKey(action));
            if (key.Length > 0 && !keys.Add(key)) return key;
        }
        return null;
    }

    public bool WebOn { get { return Flag("web") && Get("web_key").Length >= 16; } }
    public int WebPort { get { return (int)Number("web_port", 1024, 65535); } }
}

public class Stage
{
    public bool Enabled;
    public Color Fore, Back;
    public string Pulse = "none";
    public float Speed = 1;
    public long PulseForMs;
    public float At;       // minutes, or percent of the length
    public bool Percent;

    public long ThresholdMs(long totalMs) { return Percent ? (long)(totalMs * At / 100) : (long)(At * 60000); }
}
