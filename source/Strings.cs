using System.Globalization;
using System.Windows.Forms;

// Every user-visible text, in Persian and English.
public static class Strings
{
    public static readonly bool Persian = ChoosePersian(
        Program.ReadSetting("language"), CultureInfo.CurrentUICulture.TwoLetterISOLanguageName, HasPersianKeyboard());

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

    public static string Close { get { return T("بستن", "Close"); } }
    public static string BrowserFailed { get { return T("مرورگر باز نشد. آدرس:\n", "Could not open the browser. Address:\n"); } }
}
