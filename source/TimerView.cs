using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

// What the timer shows and how it is drawn; shared by the timer window and the settings preview.
public static class TimerView
{
    public const int Overtime = Settings.StageCount + 1;
    public const int DimAfterMs = 5000;
    public const int DimFadeMs = 1000;
    private const long SampleTotalMs = 600000;

    // ms > 0 rounds up, so the display reaches 00:00 exactly when time is up.
    public static string FormatTime(long ms, string format)
    {
        long seconds = ms > 0 ? (ms + 999) / 1000 : -ms / 1000;
        string sign = ms < 0 && seconds > 0 ? "-" : "";
        if (format == "hmmss")
            return string.Format("{0}{1}:{2:00}:{3:00}", sign, seconds / 3600, seconds / 60 % 60, seconds % 60);
        if (format == "m" && seconds >= 60)
            return sign + (ms > 0 ? (seconds + 59) / 60 : seconds / 60);
        return string.Format("{0}{1:00}:{2:00}", sign, seconds / 60, seconds % 60);
    }

    // 0 normal, 1..StageCount a warning stage, Overtime when time is up.
    public static int Level(Settings settings, long remainingMs, long totalMs)
    {
        if (remainingMs <= 0) return Overtime;
        int level = 0;
        long best = long.MaxValue;
        for (int i = 1; i <= Settings.StageCount; i++)
        {
            Stage stage = settings.GetStage(i);
            long threshold = stage.ThresholdMs(totalMs);
            if (stage.Enabled && remainingMs <= threshold && threshold < best)
            {
                level = i;
                best = threshold;
            }
        }
        return level;
    }

    // How long the current level has lasted, for pulses that stop after a while.
    public static long TimeInLevel(Settings settings, int level, long remainingMs, long totalMs)
    {
        if (level == Overtime) return -remainingMs;
        if (level == 0) return 0;
        return settings.GetStage(level).ThresholdMs(totalMs) - remainingMs;
    }

    // 1 is fully visible; a pulse dips it.
    public static float PulseAlpha(Stage stage, long inLevelMs)
    {
        if (stage.Pulse == "none" || (stage.PulseForMs > 0 && inLevelMs > stage.PulseForMs)) return 1f;
        double phase = Math.Max(0, inLevelMs) / 1000.0 * stage.Speed;
        if (stage.Pulse == "blink") return phase - Math.Floor(phase) < 0.5 ? 1f : 0.25f;
        return (float)(0.25 + 0.75 * (0.5 + 0.5 * Math.Cos(2 * Math.PI * phase)));
    }

    // Opacity before the first warning: full for a few seconds, then down to the dimmed value.
    public static float QuietOpacity(Settings settings, long sinceFullMs)
    {
        if (!settings.DimOn || sinceFullMs <= DimAfterMs) return settings.Opacity;
        float low = Math.Min(settings.Dim, settings.Opacity);
        float faded = Math.Min(1f, (sinceFullMs - DimAfterMs) / (float)DimFadeMs);
        return settings.Opacity + (low - settings.Opacity) * faded;
    }

    // Normal, the enabled warnings in the order a talk meets them, and overtime.
    public static List<int> DemoLevels(Settings settings)
    {
        List<int> levels = new List<int>();
        for (int i = 1; i <= Settings.StageCount; i++) if (settings.GetStage(i).Enabled) levels.Add(i);
        levels.Sort(delegate(int a, int b) { return settings.GetStage(b).ThresholdMs(SampleTotalMs).CompareTo(settings.GetStage(a).ThresholdMs(SampleTotalMs)); });
        levels.Insert(0, 0);
        levels.Add(Overtime);
        return levels;
    }

    // An example time for a level, for the preview and the test on screen.
    public static long SampleMs(Settings settings, int level, long inLevelMs)
    {
        if (level == 0) return 754000;
        return level == Overtime ? -inLevelMs - 1000 : Math.Max(1000, settings.GetStage(level).ThresholdMs(SampleTotalMs) - inLevelMs);
    }

    // The box for a monitor, by version 1 rules when the settings are the defaults.
    public static Rectangle Place(Rectangle monitor, Settings settings, int corner)
    {
        int height = (int)(monitor.Height * settings.SizePercent / 100);
        int width = (int)(height * settings.Ratio);
        int marginX = (int)(height * settings.MarginX / 100);
        int marginY = (int)(height * settings.MarginY / 100);
        bool left = corner == 1 || corner == 2;
        bool bottom = corner == 2 || corner == 3;
        int x = left ? monitor.Left + marginX : monitor.Right - marginX - width;
        int y = bottom ? monitor.Bottom - marginY - height : monitor.Top + marginY;
        return new Rectangle(x, y, width, height);
    }

    // The part of the length that is left; all of it when time is up, so the end is plain without the color.
    public static double Fraction(long remainingMs, long durationMs)
    {
        if (remainingMs <= 0 || durationMs <= 0) return 1;
        return Math.Min(1, remainingMs / (double)durationMs);
    }

    public static double SampleFraction(Settings settings, int level, long inLevelMs)
    {
        return level == 0 ? 0.7 : Fraction(SampleMs(settings, level, inLevelMs), SampleTotalMs);
    }

    // The whole bar, centered on its edge of the monitor.
    public static Rectangle PlaceBar(Rectangle monitor, Settings settings)
    {
        int thick = Math.Max(1, (int)Math.Round(monitor.Height * settings.BarSize / 100));
        bool upright = settings.BarUpright;
        int length = (int)Math.Round((upright ? monitor.Height : monitor.Width) * settings.BarLength / 100);
        if (upright)
            return new Rectangle(settings.BarEdge == "left" ? monitor.Left : monitor.Right - thick, monitor.Top + (monitor.Height - length) / 2, thick, length);
        return new Rectangle(monitor.Left + (monitor.Width - length) / 2, settings.BarEdge == "top" ? monitor.Top : monitor.Bottom - thick, length, thick);
    }

    // The remaining part: it shrinks toward the bottom, or toward the side where reading starts.
    public static Rectangle BarFill(Rectangle bar, Settings settings, double fraction)
    {
        if (settings.BarUpright)
        {
            int height = (int)Math.Ceiling(bar.Height * fraction);
            return new Rectangle(bar.X, bar.Bottom - height, bar.Width, height);
        }
        int width = (int)Math.Ceiling(bar.Width * fraction);
        return new Rectangle(Strings.Persian ? bar.Right - width : bar.X, bar.Y, width, bar.Height);
    }

    public static void DrawBar(Graphics g, Rectangle bar, Rectangle fill, Settings settings, int level, float alpha)
    {
        int a = (int)(255 * alpha);
        using (Brush track = new SolidBrush(Color.FromArgb(a, settings.Color("bar_track"))))
        using (Brush left = new SolidBrush(Color.FromArgb(a, settings.BarColor(level))))
        {
            Region old = g.Clip;
            g.ExcludeClip(fill);
            g.FillRectangle(track, bar);
            g.Clip = old;
            g.FillRectangle(left, fill);
        }
    }

    public static GraphicsPath Shape(RectangleF box, Settings settings)
    {
        GraphicsPath path = new GraphicsPath();
        float d = Math.Min(box.Height, box.Width) * settings.Radius / 50f;
        if (d < 1) { path.AddRectangle(box); return path; }
        path.AddArc(box.Left, box.Top, d, d, 180, 90);
        path.AddArc(box.Right - d, box.Top, d, d, 270, 90);
        path.AddArc(box.Right - d, box.Bottom - d, d, d, 0, 90);
        path.AddArc(box.Left, box.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    // The top right corner of a slide three times the area's height, so the box is big enough to judge;
    // with the progress bar, the whole slide.
    // inLevelMs animates the countdown and the pulse.
    public static void DrawPreview(Graphics g, Rectangle area, Settings settings, int level, long inLevelMs)
    {
        int height = settings.ShowsBar ? Math.Min(area.Height, area.Width * 9 / 16) : area.Height * 3;
        int width = height * 16 / 9;
        Rectangle slide = new Rectangle(area.Right - width, area.Top, width, height);
        if (settings.ShowsBar) area = slide = new Rectangle(area.Left + (area.Width - width) / 2, area.Top + (area.Height - height) / 2, width, height);
        using (Brush back = new LinearGradientBrush(slide, Color.FromArgb(240, 244, 250), Color.FromArgb(200, 212, 230), 90f))
            g.FillRectangle(back, area);
        using (Brush line = new SolidBrush(Color.FromArgb(150, 160, 180)))
        {
            g.FillRectangle(line, area.Left + area.Width / 12, area.Top + area.Height * 2 / 5, area.Width * 5 / 10, area.Height / 9);
            g.FillRectangle(line, area.Left + area.Width / 12, area.Top + area.Height * 2 / 3, area.Width * 4 / 10, area.Height / 14);
        }
        using (Pen edge = new Pen(Color.FromArgb(160, 160, 160)))
            g.DrawRectangle(edge, area.Left, area.Top, area.Width - 1, area.Height - 1);

        Stage stage = settings.GetStage(level);
        float opacity = level == 0 ? QuietOpacity(settings, inLevelMs) : settings.Opacity * PulseAlpha(stage, inLevelMs);
        Rectangle box = Place(slide, settings, 0);
        g.SetClip(area);
        if (settings.ShowsBar)
        {
            Rectangle bar = PlaceBar(slide, settings);
            DrawBar(g, bar, BarFill(bar, settings, SampleFraction(settings, level, inLevelMs)), settings, level, opacity);
        }
        if (settings.ShowsBox) Draw(g, box, settings, stage, FormatTime(SampleMs(settings, level, inLevelMs), settings.Format), opacity);
        g.ResetClip();
    }

    public static void Draw(Graphics g, RectangleF box, Settings settings, Stage stage, string text, float alpha)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        int a = (int)(255 * alpha);
        using (GraphicsPath shape = Shape(box, settings))
        using (Brush back = new SolidBrush(Color.FromArgb(a, stage.Back)))
        {
            g.FillPath(back, shape);
            float border = box.Height * settings.Border / 100f;
            if (border >= 0.5f)
            {
                using (GraphicsPath inner = Shape(RectangleF.Inflate(box, -border / 2, -border / 2), settings))
                using (Pen pen = new Pen(Color.FromArgb(a, settings.Color("border_color")), border))
                    g.DrawPath(pen, inner);
            }
        }
        using (FontFamily family = Family(settings.Get("font")))
        using (StringFormat format = new StringFormat(StringFormatFlags.NoWrap))
        using (Brush fore = new SolidBrush(Color.FromArgb(a, stage.Fore)))
        {
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            FontStyle style = settings.Flag("bold") ? FontStyle.Bold : FontStyle.Regular;
            if (!family.IsStyleAvailable(style)) style = FontStyle.Regular;
            float size = Math.Max(1, box.Height * settings.TextPercent / 100);
            Font font = new Font(family, size, style, GraphicsUnit.Pixel);
            // Long formats such as h:mm:ss must still fit the width.
            float width = g.MeasureString(text, font).Width;
            if (width > box.Width * 0.94f)
            {
                font.Dispose();
                font = new Font(family, Math.Max(1, size * box.Width * 0.94f / width), style, GraphicsUnit.Pixel);
            }
            using (font) g.DrawString(text, font, fore, box, format);
        }
    }

    private static FontFamily Family(string name)
    {
        try { return new FontFamily(name); }
        catch (ArgumentException) { return new FontFamily("Segoe UI"); } // not installed on this computer
    }
}
