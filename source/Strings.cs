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
    public static string OtherVersion { get { return T("نسخه‌ی تایمر با این پنجره یکی نیست", "The timer is a different version"); } }

    // The left-to-right marks keep the sign before the digits in Persian text.
    public static string AddMinute { get { return T("\u200E+1\u200E دقیقه", "+1 minute"); } }
    public static string TakeMinute { get { return T("\u200E\u22121\u200E دقیقه", "\u22121 minute"); } }
    public static string Added(string amount) { return Persian ? "\u200E" + amount + "\u200E دقیقه" : amount + " min"; }
    public static string Demo { get { return T("در حال آزمایش روی پرده", "Testing on screen"); } }

    public static string Check { get { return T("چک قبل از مراسم", "Pre-event check"); } }
    public static string CheckAgain { get { return T("بررسی دوباره", "Check again"); } }
    public static string CheckRunning { get { return T("در حال بررسی…", "Checking…"); } }
    public static string CheckSkipped { get { return T("بدون پاسخ تایمر قابل بررسی نیست.", "Cannot be checked without an answer from the timer."); } }
    public static string CheckDemo { get { return T("آزمایش روی پرده", "Test on screen"); } }
    public static string CheckDemoHelp { get { return T("«آزمایش روی پرده» حالت عادی، هشدارهای فعال و پایان وقت را هر کدام ۲ ثانیه روی اسلاید نشان می‌دهد. هنگام اجرای تایمر غیرفعال است.", "Test on screen shows the normal look, the enabled warnings and time-up on the slides for 2 seconds each. It is off while the timer runs."); } }
    public static string CheckFolder { get { return T("نوشتن در پوشه‌ی اشتراکی", "Writing to the shared folder"); } }
    public static string CheckFolderOk { get { return T("مجاز است.", "Allowed."); } }
    public static string CheckFolderFix { get { return T("روی سیستم ارائه‌دهنده، به کاربر این سیستم اجازه‌ی Change (در Sharing) و Modify (در Security) بدهید.\n", "On the presentation computer, give this computer's user Change (Sharing) and Modify (Security) permission.\n"); } }
    public static string CheckTimer { get { return T("پاسخ تایمر", "Timer response"); } }
    public static string CheckTimerOk(long ms) { return T("در " + ms + " میلی‌ثانیه پاسخ داد.", "Answered in " + ms + " ms."); }
    public static string CheckTimerSlow(long ms) { return T("کند است (" + ms + " میلی‌ثانیه). به مودم وای‌فای نزدیک‌تر شوید یا از کابل شبکه استفاده کنید.", "Slow (" + ms + " ms). Move closer to the Wi-Fi router or use a network cable."); }
    public static string CheckTimerFix { get { return T("پاسخی نرسید. تایمر را روی سیستم ارائه‌دهنده باز کنید و این پنجره را از همان پوشه اجرا کنید.", "No answer. Open the timer on the presentation computer, and run this window from the same folder."); } }
    public static string CheckVersion { get { return T("نسخه‌ی برنامه", "Program version"); } }
    public static string CheckVersionOk(string version) { return T("هر دو سیستم نسخه‌ی " + version + " دارند.", "Both computers run version " + version + "."); }
    public static string CheckVersionFix { get { return T("دو سیستم نسخه‌ی یکسان ندارند. تایمر و این پنجره را ببندید و هر دو را از یک فایل دوباره باز کنید.", "The two computers run different versions. Close the timer and this window, and open both again from the same file."); } }
    public static string CheckScreens { get { return T("نمایشگرهای سیستم ارائه‌دهنده", "Displays of the presentation computer"); } }
    public static string CheckScreensOk(string count) { return T(count + " نمایشگر پیدا شد.", count + " displays found."); }
    public static string CheckScreensOne { get { return T("فقط یک نمایشگر پیدا شد. اگر پروژکتور وصل است و همان تصویر لپ‌تاپ را نشان می‌دهد (Duplicate)، مشکلی نیست.", "Only one display found. That is fine if the projector is connected and shows the same picture as the laptop (Duplicate)."); } }
    public static string CheckShow { get { return T("اسلایدشو", "Slide show"); } }
    public static string CheckShowOk { get { return T("باز است.", "Open."); } }
    public static string CheckShowFix { get { return T("اسلایدشوی پاورپوینت باز نیست. برای آزمایش کامل، آن را باز کنید (F5) و دوباره بررسی کنید.", "No PowerPoint slide show is open. For a full test, open one (F5) and check again."); } }
    public static string CheckPower { get { return T("برق سیستم ارائه‌دهنده", "Power of the presentation computer"); } }
    public static string CheckPowerOk { get { return T("به برق وصل است.", "On mains power."); } }
    public static string CheckPowerFix { get { return T("روی باتری کار می‌کند. شارژر را وصل کنید.", "Running on battery. Plug in the charger."); } }
    public static string CheckPowerUnknown { get { return T("ویندوز وضعیت برق را گزارش نمی‌کند.", "Windows does not report the power state."); } }

    public static string HeadingDim { get { return T("کم‌رنگ تا زمان هشدار", "Dim until the warning"); } }
    public static string DimOn { get { return T("فعال", "On"); } }
    public static string DimLabel { get { return T("پررنگی قبل از هشدار (٪)", "Opacity before the warning (%)"); } }
    public static string DimHelp { get { return T("بعد از شروع، تایمر ۵ ثانیه پررنگ می‌ماند، بعد کم‌رنگ می‌شود و با اولین هشدار فعال (یا پایان وقت) دوباره پررنگ می‌شود.", "After the start the timer stays at full opacity for 5 seconds, then dims, and returns at the first enabled warning (or when time is up)."); } }

    public static string PreviewOf { get { return T("پیش‌نمایش:", "Preview:"); } }
    public static string LevelNormal { get { return T("حالت عادی", "Normal"); } }
    public static string LevelOvertime { get { return T("پایان وقت", "Time is up"); } }
    public static string Warning(int number) { return Persian ? "هشدار " + (char)('۰' + number) : "Warning " + number; }
    public static string Apply { get { return T("اعمال", "Apply"); } }
    public static string ResetDefaults { get { return T("بازگشت به پیش‌فرض", "Reset to defaults"); } }
    public static string DuplicateHotKey { get { return T("این کلید برای دو کار انتخاب شده است: ", "This key is set for two actions: "); } }
    public static string SaveSettingsFailed { get { return T("تنظیمات ذخیره نشد:\n", "Could not save the settings:\n"); } }

    public static string TabAppearance { get { return T("ظاهر", "Appearance"); } }
    public static string TabBar { get { return T("نوار پیشرفت", "Progress bar"); } }
    public static string BarHelp { get { return T("نواری باریک در لبه‌ی اسلاید که با گذشت زمان کوتاه می‌شود و در پایان وقت دوباره پر می‌شود. کرنومتر همیشه با کادر نشان داده می‌شود.", "A thin bar along an edge of the slide that gets shorter as time passes and fills again when time is up. The stopwatch always uses the box."); } }
    public static string DisplayLabel { get { return T("نمایش تایمر با", "Show the timer as"); } }
    public static string[] Displays { get { return Persian ? new[] { "کادر", "نوار", "کادر و نوار" } : new[] { "Box", "Bar", "Box and bar" }; } }
    public static string BarEdge { get { return T("محل نوار", "Bar position"); } }
    public static string[] Edges { get { return Persian ? new[] { "بالا", "پایین", "چپ", "راست" } : new[] { "Top", "Bottom", "Left", "Right" }; } }
    public static string BarSize { get { return T("ضخامت (٪ ارتفاع صفحه)", "Thickness (% of screen height)"); } }
    public static string BarLength { get { return T("طول (٪ لبه‌ی صفحه)", "Length (% of the screen edge)"); } }
    public static string BarColors { get { return T("رنگ نوار", "Bar colors"); } }
    public static string BarTrack { get { return T("زمینه‌ی نوار (زمان گذشته)", "Track (time passed)"); } }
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
    public static string[] HotKeyNames { get { return Persian ? new[] { "۵ دقیقه", "۱۰ دقیقه", "۱۵ دقیقه", "شروع / توقف", "ریست تایمر", "گوشه‌ی بعدی", "مخفی / نمایش", "بستن تایمر", "یک دقیقه بیشتر", "یک دقیقه کمتر" } : new[] { "5 minutes", "10 minutes", "15 minutes", "Start / pause", "Reset", "Next corner", "Hide / show", "Close the timer", "One minute more", "One minute less" }; } }

    public static string TabWeb { get { return T("کنترل با مرورگر", "Browser control"); } }
    public static string WebHelp { get { return T("تایمر را از مرورگر گوشی، تبلت یا هر سیستم دیگر در همین شبکه کنترل کنید. هر کسی این آدرس را داشته باشد می‌تواند تایمر را کنترل کند.", "Control the timer from the browser of a phone, tablet or any other computer on this network. Anyone with this address can control the timer."); } }
    public static string WebOn { get { return T("فعال", "On"); } }
    public static string WebPortLabel { get { return T("پورت", "Port"); } }
    public static string WebKeyLabel { get { return T("کد دسترسی", "Access key"); } }
    public static string WebNewKey { get { return T("کد جدید", "New key"); } }
    public static string WebAddress { get { return T("آدرس (با دوربین گوشی اسکن کنید)", "Address (scan with the phone's camera)"); } }
    public static string WebAddressOf(int number, int count)
    {
        if (count < 2) return WebAddress;
        return T("آدرس " + number + " از " + count + " (با دوربین گوشی اسکن کنید)", "Address " + number + " of " + count + " (scan with a phone)");
    }
    public static string WebManyAddresses(int count) { return T("سیستم ارائه‌دهنده " + count + " آدرس دارد و همه فعال‌اند. آدرسی را انتخاب کنید که با گوشی در یک شبکه است؛ معمولاً اولی.", "The presentation computer has " + count + " addresses, and all of them work. Choose the one on the phone's network, usually the first."); }
    public static string WebCopy { get { return T("کپی آدرس", "Copy address"); } }
    public static string WebPressApply { get { return T("برای فعال شدن تغییرها «اعمال» را بزنید.", "Press Apply to put the changes into effect."); } }
    public static string WebOff { get { return T("خاموش است.", "Off."); } }
    public static string WebWaiting { get { return T("در انتظار تایمر؛ تایمر باید روی سیستم ارائه‌دهنده باز باشد.", "Waiting for the timer; it must be open on the presentation computer."); } }
    public static string WebNoNetwork { get { return T("سیستم ارائه‌دهنده به شبکه وصل نیست.", "The presentation computer is not on a network."); } }
    public static string WebFailed(int port) { return T("تایمر نتوانست پورت " + port + " را باز کند؛ پورت دیگری انتخاب کنید.\n", "The timer could not open port " + port + "; choose another port.\n"); }
    public static string FirewallBlocked { get { return T("⚠ فایروال ویندوز سیستم ارائه‌دهنده جلوی اتصال گوشی را می‌گیرد.\nتا اجازه ندهید، آدرس روی گوشی باز نمی‌شود. با زدن این دکمه، پیام تأیید روی سیستم ارائه‌دهنده باز می‌شود. ویندوز تأیید مدیر سیستم را از راه دور قبول نمی‌کند؛ یک نفر باید همان‌جا تأیید کند. قبل از شروع ارائه انجامش دهید.", "⚠ Windows Firewall on the presentation computer is blocking phones.\nThe address will not open on a phone until you allow it. This button opens a confirmation on the presentation computer. Windows does not accept the administrator's approval remotely: someone must approve it there. Do it before the talks start."); } }
    public static string FirewallAllow { get { return T("اجازه در فایروال ویندوز", "Allow in Windows Firewall"); } }
    public static string FirewallAsking { get { return T("در انتظار تأیید روی سیستم ارائه‌دهنده: آنجا OK و بعد Yes را بزنید.", "Waiting for the presentation computer: press OK there, then Yes."); } }
    public static string FirewallAllowed { get { return T("✓ فایروال ویندوز جلوی اتصال را نمی‌گیرد (یا خاموش است).\nاگر آنتی‌ویروس سیستم ارائه‌دهنده فایروال جداگانه دارد، برنامه نمی‌تواند آن را بررسی کند: اگر آدرس روی گوشی باز نشد، SlideTimer.exe یا همین پورت را در آن هم مجاز کنید.", "✓ Windows Firewall is not blocking the connection (or is off).\nIf the antivirus on the presentation computer has its own firewall, this program cannot check it: if the address does not open on a phone, allow SlideTimer.exe or this port there too."); } }
    public static string FirewallAsk { get { return T("از پنجره‌ی کنترل درخواست شده که فایروال ویندوز به تایمر اجازه‌ی اتصال بدهد، تا بتوان آن را از مرورگر گوشی کنترل کرد.\n\nاگر OK را بزنید، ویندوز تأیید مدیر سیستم را می‌خواهد.", "The control window asks to let the timer through Windows Firewall, so that it can be controlled from a phone's browser.\n\nIf you press OK, Windows asks for an administrator's permission."); } }
    public static string FirewallFailed { get { return T("اجازه‌ی فایروال تنظیم نشد:\n", "Could not set the firewall permission:\n"); } }
    public static string WebWrongKey { get { return T("آدرس درست نیست یا کد آن عوض شده است. آدرس جدید را از تنظیمات پیشرفته بگیرید.", "This address is wrong or its key has changed. Get the new address from Advanced settings."); } }
    public static string WebBadHotKey { get { return T("این کلید میانبر درست نیست (مثال: Ctrl+Alt+S): ", "This hotkey is not valid (example: Ctrl+Alt+S): "); } }
    public static string WebTabControl { get { return T("کنترل", "Control"); } }
    public static string WebApplied { get { return T("اعمال شد", "Applied"); } }
    public static string WebLoading { get { return T("در حال دریافت…", "Loading…"); } }
    public static string WebHotKeyHint { get { return T("کلیدهای جدید را بزنید یا بنویسید، مثل Ctrl+Alt+S. کادر خالی یعنی بدون کلید. این کلیدها روی سیستم ارائه‌دهنده کار می‌کنند.", "Press the new keys or type them, like Ctrl+Alt+S. An empty box means no key. These keys work on the presentation computer."); } }

    public static string Close { get { return T("بستن", "Close"); } }
    public static string BrowserFailed { get { return T("مرورگر باز نشد. آدرس:\n", "Could not open the browser. Address:\n"); } }
}
