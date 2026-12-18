using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Text;

// What the web page can ask for. Runs on server threads: commands are queued for the timer's own thread,
// and settings go through settings.ini exactly as the settings dialog does it.
public class WebControl
{
    private static readonly object SaveLock = new object();

    private readonly Func<string> _status;
    private readonly Action<string> _command;

    public WebControl(Func<string> status, Action<string> command)
    {
        _status = status;
        _command = command;
    }

    public HttpReply Handle(HttpCall call)
    {
        try
        {
            switch (call.Method + " " + call.Path)
            {
                case "GET /": return HttpReply.Of("text/html; charset=utf-8", Encoding.UTF8.GetBytes(Page()));
                case "GET /status": return Json(_status());
                case "POST /cmd":
                    string command = call.Body.Trim();
                    if (!IsCommand(command)) return HttpReply.Text(400, "Unknown command");
                    _command(command);
                    return HttpReply.Text(200, "ok");
                case "GET /settings": return Json(SettingsJson(Settings.Load()));
                case "POST /settings": return Save(call.Body);
                case "POST /preview": return Preview(call);
                default: return HttpReply.Text(404, "Not found");
            }
        }
        catch (Exception ex)
        {
            if (!(ex is IOException || ex is UnauthorizedAccessException)) throw;
            return HttpReply.Text(500, Strings.SaveSettingsFailed + ex.Message);
        }
    }

    private static HttpReply Json(string json) { return HttpReply.Of("application/json; charset=utf-8", Encoding.UTF8.GetBytes(json)); }

    // The same commands as the control window's .req files.
    public static bool IsCommand(string command)
    {
        int minutes;
        if (int.TryParse(command, NumberStyles.None, CultureInfo.InvariantCulture, out minutes)) return minutes >= 1 && minutes <= SlideTimer.MaxMinutes;
        return Array.IndexOf(new[] { "up", "start", "pause", "reset", "plus", "minus", "corner0", "corner1", "corner2", "corner3", "show", "hide", "quit" }, command) >= 0;
    }

    // Only the settings on the page may be changed from it: not the language, and not the web access itself.
    private static Settings Merge(string body)
    {
        HashSet<string> allowed = new HashSet<string>();
        foreach (SettingsPage page in SettingsSchema.Pages())
            foreach (Field field in page.Fields) if (field.Key != null) allowed.Add(field.Key);
        Settings settings = Settings.Load();
        foreach (string line in body.Split('\n'))
        {
            int equals = line.IndexOf('=');
            if (equals <= 0) continue;
            string key = line.Substring(0, equals);
            string value = line.Substring(equals + 1).Trim();
            if (allowed.Contains(key) && value.Length <= 100) settings.Set(key, value);
        }
        return settings;
    }

    // The first hotkey that is not a usable key, or null.
    private static string BadHotKey(Settings settings)
    {
        foreach (string action in Settings.HotKeyActions)
        {
            string text = settings.Get("key_" + action);
            if (text != "none" && Settings.ParseHotKey(text) == System.Windows.Forms.Keys.None) return text;
        }
        return null;
    }

    private static HttpReply Save(string body)
    {
        lock (SaveLock)
        {
            Settings settings = Merge(body);
            string bad = BadHotKey(settings);
            if (bad != null) return HttpReply.Text(400, Strings.WebBadHotKey + bad);
            string duplicate = settings.DuplicateHotKey();
            if (duplicate != null) return HttpReply.Text(400, Strings.DuplicateHotKey + duplicate);
            settings.Save();
            return HttpReply.Text(200, "ok");
        }
    }

    private static HttpReply Preview(HttpCall call)
    {
        int level;
        int.TryParse(call.Get("level"), NumberStyles.None, CultureInfo.InvariantCulture, out level);
        if (level < 0 || level > TimerView.Overtime) level = 0;
        Settings settings = Merge(call.Body);
        using (Bitmap bitmap = new Bitmap(720, 330))
        using (Graphics g = Graphics.FromImage(bitmap))
        using (MemoryStream stream = new MemoryStream())
        {
            TimerView.DrawPreview(g, new Rectangle(0, 0, bitmap.Width, bitmap.Height), settings, level, level == 0 ? TimerView.DimAfterMs + TimerView.DimFadeMs : 0);
            bitmap.Save(stream, ImageFormat.Png);
            return HttpReply.Of("image/png", stream.ToArray());
        }
    }

    private static string SettingsJson(Settings settings)
    {
        StringBuilder json = new StringBuilder("{\"pages\":[");
        Dictionary<string, string> values = new Dictionary<string, string>();
        Dictionary<string, string> defaults = new Dictionary<string, string>();
        SettingsPage[] pages = SettingsSchema.Pages();
        for (int p = 0; p < pages.Length; p++)
        {
            json.Append(p > 0 ? "," : "").Append("{\"title\":").Append(Text(pages[p].Title)).Append(",\"fields\":[");
            for (int i = 0; i < pages[p].Fields.Count; i++)
            {
                Field field = pages[p].Fields[i];
                json.Append(i > 0 ? "," : "").Append("{\"kind\":").Append(Text(field.Kind)).Append(",\"label\":").Append(Text(field.Label));
                if (field.Key != null)
                {
                    json.Append(",\"key\":").Append(Text(field.Key));
                    values[field.Key] = Value(settings, field);
                    defaults[field.Key] = Settings.Default(field.Key);
                }
                if (field.Kind == "number")
                    json.Append(",\"min\":").Append(Number(field.Min)).Append(",\"max\":").Append(Number(field.Max)).Append(",\"decimals\":").Append(field.Decimals);
                if (field.Kind == "choice")
                    json.Append(",\"values\":").Append(List(field.Values)).Append(",\"texts\":").Append(List(field.Texts));
                json.Append('}');
            }
            json.Append("]}");
        }
        List<string> fonts = new List<string>();
        foreach (FontFamily family in FontFamily.Families) fonts.Add(family.Name);
        json.Append("],\"values\":").Append(Map(values)).Append(",\"defaults\":").Append(Map(defaults))
            .Append(",\"fonts\":").Append(List(fonts.ToArray())).Append(",\"levels\":").Append(List(SettingsSchema.LevelNames())).Append('}');
        return json.ToString();
    }

    // The value in force, so a bad one in a hand-edited file shows as its default.
    private static string Value(Settings settings, Field field)
    {
        switch (field.Kind)
        {
            case "number": return Number(settings.Number(field.Key, field.Min, field.Max));
            case "check": return settings.Flag(field.Key) ? "1" : "0";
            case "choice": return settings.Choice(field.Key, field.Values);
            case "color": return ColorTranslator.ToHtml(Color.FromArgb(settings.Color(field.Key).ToArgb()));
            case "hotkey": return Settings.FormatHotKey(Settings.ParseHotKey(settings.Get(field.Key)));
            default: return settings.Get(field.Key);
        }
    }

    private static string Page()
    {
        string page;
        using (Stream stream = typeof(WebControl).Assembly.GetManifestResourceStream("web.html"))
        using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
            page = reader.ReadToEnd();
        Dictionary<string, string> strings = new Dictionary<string, string>
        {
            { "title", Strings.ControlTitle }, { "control", Strings.WebTabControl }, { "settings", Strings.AdvancedSettings },
            { "min5", Strings.Minutes(5) }, { "min10", Strings.Minutes(10) }, { "min15", Strings.Minutes(15) }, { "stopwatch", Strings.Stopwatch },
            { "custom", Strings.Custom }, { "customMinutes", Strings.CustomMinutes },
            { "start", Strings.Start }, { "pause", Strings.Pause }, { "resume", Strings.Resume }, { "reset", Strings.Reset },
            { "plus", Strings.AddMinute }, { "minus", Strings.TakeMinute }, { "added", Strings.Added("{0}") }, { "demo", Strings.Demo },
            { "corner0", Strings.Corners[0] }, { "corner1", Strings.Corners[1] }, { "corner2", Strings.Corners[2] }, { "corner3", Strings.Corners[3] },
            { "show", Strings.Show }, { "hide", Strings.Hide }, { "quit", Strings.Quit }, { "quitConfirm", Strings.QuitConfirm },
            { "disconnected", Strings.Disconnected }, { "overtime", Strings.Overtime }, { "running", Strings.Running }, { "paused", Strings.Paused }, { "ready", Strings.Ready },
            { "preview", Strings.PreviewOf }, { "apply", Strings.Apply }, { "defaults", Strings.ResetDefaults }, { "applied", Strings.WebApplied },
            { "loading", Strings.WebLoading }, { "hotkeyHint", Strings.WebHotKeyHint }, { "sendFailed", Strings.SendFailed }
        };
        return page.Replace("{{lang}}", Strings.LanguageCode).Replace("{{dir}}", Strings.Persian ? "rtl" : "ltr")
            .Replace("{{title}}", Strings.ControlTitle).Replace("{{strings}}", Map(strings));
    }

    // ----- JSON -----

    // Also escapes <, so the text is safe inside a script element.
    public static string Text(string value)
    {
        StringBuilder json = new StringBuilder("\"");
        foreach (char c in value ?? "")
        {
            if (c == '"' || c == '\\') json.Append('\\').Append(c);
            else if (c < ' ' || c == '<' || c == '\u2028' || c == '\u2029') json.Append("\\u").Append(((int)c).ToString("x4"));
            else json.Append(c);
        }
        return json.Append('"').ToString();
    }

    private static string Number(float value) { return value.ToString("0.##", CultureInfo.InvariantCulture); }

    private static string List(string[] values)
    {
        string[] items = new string[values.Length];
        for (int i = 0; i < values.Length; i++) items[i] = Text(values[i]);
        return "[" + string.Join(",", items) + "]";
    }

    private static string Map(Dictionary<string, string> values)
    {
        List<string> items = new List<string>();
        foreach (KeyValuePair<string, string> pair in values) items.Add(Text(pair.Key) + ":" + Text(pair.Value));
        return "{" + string.Join(",", items.ToArray()) + "}";
    }
}
