using System.Globalization;
using System.Windows.Forms;

// Every user-visible text, in Persian and English.
public static class Strings
{
    public static readonly bool Persian = ChoosePersian(
        Settings.Load().Get("language"), CultureInfo.CurrentUICulture.TwoLetterISOLanguageName, HasPersianKeyboard());

    // An explicit choice wins; otherwise Persian Windows, or a Persian keyboard on English Windows (common in Iran).
    public static bool ChoosePersian(string setting, string uiLanguage, bool persianKeyboard)
    {
        if (setting == "fa") return true;
        if (setting == "en") return false;
        return uiLanguage == "fa" || persianKeyboard;
    }

    private static bool HasPersianKeyboard()
    {
        foreach (InputLanguage language in InputLanguage.InstalledInputLanguages)
            if (language.Culture.TwoLetterISOLanguageName == "fa") return true;
        return false;
    }

    private static string T(string fa, string en) { return Persian ? fa : en; }

    public static RightToLeft Rtl { get { return Persian ? RightToLeft.Yes : RightToLeft.No; } }
    public static string LanguageCode { get { return T("fa", "en"); } }
    public static string OtherLanguage { get { return T("English", "فارسی"); } }
    public static string SaveFailed { get { return T("زبان ذخیره نشد:\n", "Could not save the language:\n"); } }

    public static string AppName { get { return T("تایمر ارائه", "Presentation Timer"); } }
    public static string ChooseTimer { get { return T("تایمر\n(روی سیستم ارائه‌دهنده)", "Timer\n(on the presentation computer)"); } }
    public static string ChooseControl { get { return T("پنجره‌ی کنترل\n(روی سیستم کنترل‌کننده)", "Control window\n(on the control computer)"); } }

    public static string AlreadyRunning { get { return T("تایمر از قبل باز است.", "The timer is already open."); } }
    public static string HotKeysTaken { get { return T("این کلیدها را برنامه‌ی دیگری گرفته و کار نمی‌کنند:\n", "Another program has taken these keys, so they do not work:\n"); } }
    public static string RemoteFailed { get { return T("کنترل از راه دور کار نمی‌کند، ولی کلیدهای میانبر فعال‌اند:\n", "Remote control does not work, but the hotkeys do:\n"); } }

    public static string ControlTitle { get { return T("کنترل تایمر", "Timer Control"); } }
    public static string About { get { return T("درباره برنامه", "About"); } }
    public static string Custom { get { return T("زمان دلخواه (دقیقه)", "Custom (minutes)"); } }
    public static string CustomMinutes { get { return T("تعداد دقیقه‌ی دلخواه", "Custom number of minutes"); } }
    public static string Reset { get { return T("ریست تایمر", "Reset timer"); } }
    public static string Quit { get { return T("بستن تایمر", "Close timer"); } }
    public static string QuitConfirm { get { return T("تایمر بسته شود؟ اجرای دوباره فقط از روی سیستم ارائه‌دهنده ممکن است.", "Close the timer? It can only be started again on the presentation computer."); } }
    public static string Disconnected { get { return T("ارتباط با تایمر قطع است", "No connection to the timer"); } }
    public static string SendFailed { get { return T("دستور ارسال نشد؛ دوباره بزن", "Command not sent; press again"); } }
    public static string Overtime { get { return T("وقت تمام شده؛ شمارش منفی", "Time is up; counting overtime"); } }
    public static string Running { get { return T("در حال اجرا", "Running"); } }
    public static string Paused { get { return T("متوقف", "Paused"); } }
    public static string Ready { get { return T("آماده‌ی شروع", "Ready"); } }
    public static string Start { get { return T("شروع", "Start"); } }
    public static string Pause { get { return T("توقف", "Pause"); } }
    public static string Resume { get { return T("ادامه", "Resume"); } }
    public static string Show { get { return T("نمایش تایمر", "Show timer"); } }
    public static string Hide { get { return T("مخفی کردن", "Hide timer"); } }

    // Same numbering as the timer: 0 top right, 1 top left, 2 bottom left, 3 bottom right.
    public static string[] Corners
    {
        get { return Persian ? new[] { "بالا راست", "بالا چپ", "پایین چپ", "پایین راست" } : new[] { "Top right", "Top left", "Bottom left", "Bottom right" }; }
    }

    public static string Minutes(int minutes) { return Persian ? minutes + " دقیقه" : minutes + " min"; }

    public static string AdvancedSettings { get { return T("تنظیمات پیشرفته", "Advanced settings"); } }
    public static string Stopwatch { get { return T("کرنومتر", "Stopwatch"); } }
    public static string OldTimer { get { return T("تایمر نسخه‌ی قدیمی است؛ به‌روزش کنید", "The timer is an older version; update it"); } }

    public static string PreviewOf { get { return T("پیش‌نمایش:", "Preview:"); } }
    public static string LevelNormal { get { return T("حالت عادی", "Normal"); } }
    public static string LevelOvertime { get { return T("پایان وقت", "Time is up"); } }
    public static string Warning(int number) { return Persian ? "هشدار " + (char)('۰' + number) : "Warning " + number; }
    public static string Apply { get { return T("اعمال", "Apply"); } }
    public static string ResetDefaults { get { return T("بازگشت به پیش‌فرض", "Reset to defaults"); } }
    public static string DuplicateHotKey { get { return T("این کلید برای دو کار انتخاب شده است: ", "This key is set for two actions: "); } }
    public static string SaveSettingsFailed { get { return T("تنظیمات ذخیره نشد:\n", "Could not save the settings:\n"); } }

    public static string TabAppearance { get { return T("ظاهر", "Appearance"); } }
    public static string TabStages { get { return T("هشدارها", "Warnings"); } }
    public static string TabHotKeys { get { return T("کلیدهای میانبر", "Hotkeys"); } }
    public static string HeadingBox { get { return T("کادر", "Box"); } }
    public static string HeadingText { get { return T("متن", "Text"); } }
    public static string HeadingScreen { get { return T("نمایشگر", "Display"); } }
    public static string BoxSize { get { return T("ارتفاع کادر (٪ ارتفاع صفحه)", "Box height (% of screen height)"); } }
    public static string BoxRatio { get { return T("نسبت عرض به ارتفاع", "Width to height ratio"); } }
    public static string MarginX { get { return T("فاصله از لبه‌ی چپ یا راست (٪ ارتفاع کادر)", "Distance from left or right edge (% of box height)"); } }
    public static string MarginY { get { return T("فاصله از لبه‌ی بالا یا پایین (٪ ارتفاع کادر)", "Distance from top or bottom edge (% of box height)"); } }
    public static string Radius { get { return T("گردی گوشه‌ها (٪)", "Corner rounding (%)"); } }
    public static string BorderWidth { get { return T("ضخامت حاشیه (٪ ارتفاع کادر)", "Border width (% of box height)"); } }
    public static string BorderColor { get { return T("رنگ حاشیه", "Border color"); } }
    public static string OpacityLabel { get { return T("پررنگی (٪)", "Opacity (%)"); } }
    public static string FontLabel { get { return T("فونت", "Font"); } }
    public static string Bold { get { return T("ضخیم", "Bold"); } }
    public static string TextSize { get { return T("اندازه‌ی عدد (٪ ارتفاع کادر)", "Digit size (% of box height)"); } }
    public static string FormatLabel { get { return T("نمایش زمان", "Time format"); } }
    public static string[] Formats { get { return Persian ? new[] { "دقیقه:ثانیه (12:34)", "ساعت:دقیقه:ثانیه (0:12:34)", "فقط دقیقه (13)" } : new[] { "Minutes:seconds (12:34)", "Hours:minutes:seconds (0:12:34)", "Minutes only (13)" }; } }
    public static string MonitorLabel { get { return T("نمایشگر تایمر", "Timer display"); } }
    public static string MonitorAuto { get { return T("خودکار (همان‌جا که اسلایدشو است)", "Automatic (where the slide show is)"); } }
    public static string MonitorPrimary { get { return T("نمایشگر اصلی", "Main display"); } }
    public static string MonitorNumber(int number) { return Persian ? "نمایشگر " + (char)('۰' + number) + " سیستم ارائه‌دهنده" : "Display " + number + " of the presentation computer"; }
    public static string TextColor { get { return T("رنگ عدد", "Digit color"); } }
    public static string BackColorLabel { get { return T("رنگ زمینه", "Background color"); } }
    public static string PulseLabel { get { return T("پالس", "Pulse"); } }
    public static string[] Pulses { get { return Persian ? new[] { "بدون پالس", "چشمک", "کم‌رنگ و پررنگ شدن" } : new[] { "None", "Blink", "Fade in and out" }; } }
    public static string PulseSpeed { get { return T("سرعت پالس (بار در ثانیه، حداکثر ۳)", "Pulse speed (per second, at most 3)"); } }
    public static string PulseFor { get { return T("مدت پالس (ثانیه، ۰ یعنی تا آخر)", "Pulse for (seconds, 0 means throughout)"); } }
    public static string StageOn { get { return T("فعال", "On"); } }
    public static string StageAt { get { return T("شروع از باقی‌مانده‌ی", "Starts when remaining is"); } }
    public static string StageUnit { get { return T("واحد", "Unit"); } }
    public static string[] Units { get { return Persian ? new[] { "دقیقه", "درصد کل زمان" } : new[] { "Minutes", "Percent of the length" }; } }
    public static string HotKeyHelp { get { return T("روی هر کادر کلیک کنید و کلید جدید را با Ctrl یا Alt بزنید. Delete کلید را حذف می‌کند. این کلیدها روی سیستم ارائه‌دهنده کار می‌کنند.", "Click a box and press the new keys with Ctrl or Alt. Delete removes the key. These keys work on the presentation computer."); } }
    public static string[] HotKeyNames { get { return Persian ? new[] { "۵ دقیقه", "۱۰ دقیقه", "۱۵ دقیقه", "شروع / توقف", "ریست تایمر", "گوشه‌ی بعدی", "مخفی / نمایش", "بستن تایمر" } : new[] { "5 minutes", "10 minutes", "15 minutes", "Start / pause", "Reset", "Next corner", "Hide / show", "Close the timer" }; } }

    public static string Close { get { return T("بستن", "Close"); } }
    public static string BrowserFailed { get { return T("مرورگر باز نشد. آدرس:\n", "Could not open the browser. Address:\n"); } }
}
