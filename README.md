<div dir="rtl">

<p align="center"><img src="docs/header.png" alt="تایمر ارائه: زمان باقی‌مانده روی اسلاید و همان زمان در صفحه‌ی کنترل گوشی"></p>

# تایمر ارائه

<p align="center">
<a href="https://github.com/darajoukar/PresentationTimer/actions/workflows/build.yml"><img src="https://github.com/darajoukar/PresentationTimer/actions/workflows/build.yml/badge.svg" alt="Build"></a>
<a href="https://github.com/darajoukar/PresentationTimer/releases/latest"><img src="https://img.shields.io/github/v/release/darajoukar/PresentationTimer" alt="Release"></a>
<a href="https://github.com/darajoukar/PresentationTimer/releases"><img src="https://img.shields.io/github/downloads/darajoukar/PresentationTimer/total" alt="Downloads"></a>
</p>

تایمر شمارش معکوس بی‌صدا و مینیمال که روی اسلایدشوی پاورپوینت دیده می‌شود و از یک سیستم دیگر در شبکه کنترل می‌شود.

<p align="center" dir="rtl">
  <a href="https://github.com/darajoukar/PresentationTimer/releases/latest/download/SlideTimer.exe"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/download-fa-dark.svg"><img src="docs/ui/download-fa-light.svg" alt="دانلود"></picture></a>
  <a href="https://github.com/darajoukar/PresentationTimer/releases"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/releases-fa-dark.svg"><img src="docs/ui/releases-fa-light.svg" alt="نسخه‌ها"></picture></a>
  <a href="https://github.com/darajoukar/PresentationTimer/issues"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/report-fa-dark.svg"><img src="docs/ui/report-fa-light.svg" alt="گزارش مشکل"></picture></a>
  <a href="#presentation-timer"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/to-en-dark.svg"><img src="docs/ui/to-en-light.svg" alt="English"></picture></a>
</p>

<p align="center" dir="rtl">
  <a name="chip-winpt-fa"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/chip-winpt-fa-dark.svg"><img src="docs/ui/chip-winpt-fa-light.svg" alt="ویندوز"></picture></a>
  <a name="chip-ppt-fa"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/chip-ppt-fa-dark.svg"><img src="docs/ui/chip-ppt-fa-light.svg" alt="پاورپوینت"></picture></a>
  <a name="chip-csharp-fa"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/chip-csharp-fa-dark.svg"><img src="docs/ui/chip-csharp-fa-light.svg" alt="C#"></picture></a>
  <a name="chip-dotnet-fa"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/chip-dotnet-fa-dark.svg"><img src="docs/ui/chip-dotnet-fa-light.svg" alt=".NET Framework"></picture></a>
  <a name="chip-lan-fa"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/chip-lan-fa-dark.svg"><img src="docs/ui/chip-lan-fa-light.svg" alt="شبکه‌ی محلی"></picture></a>
</p>

<p align="center"><img src="docs/timer.gif" width="800" alt="تایمر در گوشه‌ی اسلایدشو: دقیقه‌ی آخر سفید و پایان وقت قرمز با شمارش منفی"></p>

<p align="center"><img src="docs/states.png" alt="حالت عادی، دقیقه‌ی آخر، پایان وقت"><br>حالت عادی · دقیقه‌ی آخر · پایان وقت و شمارش منفی</p>

<p align="center"><img src="docs/control.png" width="300" alt="پنجره‌ی کنترل"> <img src="docs/settings.png" width="560" alt="تنظیمات پیشرفته"></p>

<p align="center"><img src="docs/web.png" width="300" alt="صفحه‌ی کنترل در مرورگر گوشی"><br>کنترل از مرورگر گوشی</p>

## <a name="icon-story" id="داستان-این-برنامه"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/icon-story-dark.svg"><img src="docs/ui/icon-story-light.svg" alt=""></picture></a> داستان این برنامه

این برنامه برای **بیست‌ونهمین همایش ملی و دهمین همایش بین‌المللی بهداشت محیط** ساخته شد که ۲۴ تا ۲۶ آذر ۱۴۰۵ در بوشهر برگزار شد.

در همایش یک لپ‌تاپ برای ارائه‌ی همه‌ی سخنران‌ها بود و همه‌ی ارائه‌ها با پاورپوینت بود. برای اینکه هر سخنران وقتش را ببیند، تایمری لازم بود که:

- روی خود اسلایدها دیده شود، ولی کوچک و مینیمال باشد و مزاحم ارائه نشود؛
- بی‌صدا باشد و پایان وقت را فقط با تصویر نشان دهد؛
- به فایل پاورپوینت سخنران‌ها دست نزند؛
- از یک سیستم دیگر کنترل شود، تا پشتیبان همایش بدون رفتن سراغ لپ‌تاپ ارائه، تایمر هر سخنران را تنظیم و شروع کند.

برنامه در طول همایش استفاده شد و بدون مشکل کار کرد.

## <a name="icon-features" id="ویژگی‌ها"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/icon-features-dark.svg"><img src="docs/ui/icon-features-light.svg" alt=""></picture></a> ویژگی‌ها

- شمارش معکوس سفید روی زمینه‌ی سیاه در گوشه‌ی اسلایدشو، همیشه روی پاورپوینت
- مدت ۵، ۱۰ یا ۱۵ دقیقه، یا زمان دلخواه از ۱ تا ۱۸۰ دقیقه
- دقیقه‌ی آخر: رنگ‌ها برعکس می‌شوند (زمینه‌ی سفید، عدد سیاه)
- پایان وقت: زمینه قرمز می‌شود و شمارش منفی (`-00:01`، `-00:02`، ...) تا زدن «توقف» ادامه پیدا می‌کند
- بی‌صدا؛ فوکوس را از پاورپوینت نمی‌گیرد و جلوی کلیک و کلیکر سخنران را نمی‌گیرد
- پیدا کردن خودکار نمایشگری که اسلایدشو روی آن است (مثلاً پروژکتور)
- انتخاب هر کدام از چهار گوشه، و مخفی کردن تایمر
- کنترل از سیستم دیگر در شبکه‌ی محلی، فقط با اشتراک‌گذاری فایل خود ویندوز (پروتکل SMB)؛ بدون نصب سرور، باز کردن پورت جدید یا اینترنت ([جزئیات](#ارتباط-تحت-شبکه))
- کنترل از مرورگر گوشی، تبلت یا هر سیستم دیگر در همان شبکه، بدون نصب برنامه ([جزئیات](#کنترل-با-مرورگر))؛ در حالت پیش‌فرض خاموش است
- کلیدهای میانبر روی سیستم ارائه‌دهنده، به‌عنوان پشتیبان
- یک فایل اجرایی، بدون نیاز به نصب
- کرنومتر (شمارش رو به بالا)
- کم یا زیاد کردن زمان، یک دقیقه‌یک دقیقه، وسط ارائه و بدون توقف تایمر
- [چک قبل از مراسم](#چک-قبل-از-مراسم): پوشه‌ی اشتراکی، پاسخ تایمر، نسخه، نمایشگرها، اسلایدشو و برق، به‌همراه آزمایش رنگ‌ها روی پرده
- نوار پیشرفت (اختیاری): نواری باریک در لبه‌ی اسلاید، به‌جای کادر یا همراه آن ([جزئیات](#نوار-پیشرفت))
- کم‌رنگ تا زمان هشدار (اختیاری): تایمر ۵ ثانیه بعد از شروع کم‌رنگ می‌شود و با اولین هشدار برمی‌گردد
- تنظیمات پیشرفته (منوی پنجره‌ی کنترل): اندازه، نسبت، فاصله از لبه‌ها، گردی گوشه‌ها، حاشیه، پررنگی، فونت، شکل نمایش زمان و نمایشگر تایمر؛ رنگ‌ها؛ تا سه مرحله‌ی هشدار (بر حسب دقیقه یا درصد زمان) و پایان وقت، هر کدام با رنگ و پالس (چشمک یا کم‌رنگ و پررنگ شدن)؛ و تغییر کلیدهای میانبر. پیش‌فرض‌ها همان ظاهر نسخه‌ی ۱ است
- رابط فارسی و انگلیسی؛ زبان از ویندوز یا صفحه‌کلید فارسی تشخیص داده می‌شود و با گزینه‌ی English / فارسی در منو عوض می‌شود

## <a name="icon-requirements" id="پیش‌نیاز"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/icon-requirements-dark.svg"><img src="docs/ui/icon-requirements-light.svg" alt=""></picture></a> پیش‌نیاز

- ویندوز ۱۰ یا ۱۱ (‏‎.NET Framework 4‎ که همراه ویندوز است)
- پاورپوینت

## <a name="icon-setup" id="راه‌اندازی"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/icon-setup-dark.svg"><img src="docs/ui/icon-setup-light.svg" alt=""></picture></a> راه‌اندازی

1. فایل `SlideTimer.exe` را از بخش [Releases](../../releases) دانلود کنید.
2. آن را در یک پوشه روی **سیستم ارائه‌دهنده** بگذارید و پوشه را با **سیستم کنترل‌کننده** به اشتراک بگذارید. سیستم کنترل‌کننده باید اجازه‌ی نوشتن در این پوشه را داشته باشد (بخش [ارتباط تحت شبکه](#ارتباط-تحت-شبکه)).
3. روی سیستم ارائه‌دهنده برنامه را اجرا کنید و **«تایمر»** را بزنید.
4. روی سیستم کنترل‌کننده **همان فایل را از پوشه‌ی شبکه** اجرا کنید و **«پنجره‌ی کنترل»** را بزنید. فایل را روی سیستم کنترل‌کننده کپی نکنید؛ ارتباط دو سیستم از طریق پوشه‌ی `remote` کنار همین فایل است.

اگر سیستم دومی ندارید، فقط مرحله‌ی ۳ کافی است و تایمر با کلیدهای میانبر کنترل می‌شود.

زبان و تنظیمات پیشرفته در فایل `settings.ini` کنار برنامه ذخیره می‌شوند. چون هر دو سیستم همین فایل را از یک پوشه اجرا می‌کنند، تنظیمات بین آن‌ها مشترک است: تغییر تنظیمات در پنجره‌ی کنترل با زدن «اعمال» ظرف یک ثانیه روی تایمر دیده می‌شود. برای بردن همین ظاهر به سیستم دیگر، `settings.ini` را کنار برنامه کپی کنید. «بازگشت به پیش‌فرض» ظاهر نسخه‌ی ۱ را برمی‌گرداند.

هر دو سیستم باید یک نسخه از برنامه را اجرا کنند؛ نسخه‌ی 2.2 با نسخه‌های قبلی کار نمی‌کند. اگر نسخه‌ی تایمر فرق داشته باشد، پنجره‌ی کنترل پیغام می‌دهد؛ پنجره‌ی کنترل قدیمی با تایمر جدید «ارتباط با تایمر قطع است» نشان می‌دهد.

### روال هر ارائه

انتخاب مدت ← «شروع» وقتی سخنران شروع به صحبت کرد ← «توقف» در پایان ← انتخاب مدت سخنران بعدی.

وقتی تایمر در حال اجراست، دکمه‌های مدت و «ریست تایمر» قفل‌اند تا یک کلیک اشتباه وقت سخنران را پاک نکند.

اگر وسط ارائه وقت سخنران عوض شد، **+1 دقیقه** یا **−1 دقیقه** را بزنید. تغییر کنار وضعیت نوشته می‌شود. وقتی یک دقیقه یا کمتر مانده، −1 غیرفعال است تا تایمر ناگهان قرمز نشود. «ریست تایمر» مدت اصلی را برمی‌گرداند. این دکمه‌ها در کرنومتر کار نمی‌کنند.

اگر ارتباط شبکه قطع شود، تایمر روی سیستم ارائه‌دهنده به شمارش ادامه می‌دهد و پنجره‌ی کنترل پس از وصل شدن دوباره خودش برمی‌گردد.

### چک قبل از مراسم

در منوی پنجره‌ی کنترل، **چک قبل از مراسم** را بزنید. برنامه اجازه‌ی نوشتن در پوشه، زمان پاسخ تایمر، یکی بودن نسخه‌ها، تعداد نمایشگرها، باز بودن اسلایدشو و وصل بودن سیستم ارائه‌دهنده به برق را بررسی می‌کند و برای هر مشکل راه‌حل را می‌نویسد.

**آزمایش روی پرده** حالت عادی، هشدارهای فعال و پایان وقت را هر کدام ۲ ثانیه روی اسلاید نشان می‌دهد تا رنگ‌ها را روی پروژکتور ببینید. هنگام اجرای تایمر غیرفعال است.

### نوار پیشرفت

در **تنظیمات پیشرفته**، زبانه‌ی **نوار پیشرفت**، انتخاب کنید تایمر با **کادر** (پیش‌فرض)، **نوار** یا **کادر و نوار** نشان داده شود. محل نوار (بالا، پایین، چپ یا راست)، ضخامت، طول و رنگ آن برای حالت عادی، هر هشدار، پایان وقت و زمینه جداگانه تنظیم می‌شود.

نوار با گذشت زمان کوتاه می‌شود و در پایان وقت دوباره کامل و قرمز می‌شود. پررنگی، پالس هشدارها و «کم‌رنگ تا زمان هشدار» روی نوار هم اثر دارند. کرنومتر مدت کل ندارد، پس همیشه با کادر نشان داده می‌شود.

### کلیدهای میانبر (روی سیستم ارائه‌دهنده)

کلیدهای پیش‌فرض؛ در «تنظیمات پیشرفته» قابل تغییرند.

| کلید | کار |
|---|---|
| <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>1</kbd> / <kbd>2</kbd> / <kbd>3</kbd> | انتخاب ۵ / ۱۰ / ۱۵ دقیقه |
| <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>S</kbd> | شروع / توقف |
| <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>↑</kbd> / <kbd>↓</kbd> | یک دقیقه بیشتر / کمتر |
| <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>R</kbd> | ریست تایمر |
| <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>C</kbd> | رفتن به گوشه‌ی بعدی |
| <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>H</kbd> | مخفی / نمایش |
| <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>Q</kbd> | بستن تایمر |

## <a name="icon-network" id="ارتباط-تحت-شبکه"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/icon-network-dark.svg"><img src="docs/ui/icon-network-light.svg" alt=""></picture></a> ارتباط تحت شبکه

### روش کار

دو برنامه مستقیم به هم وصل نمی‌شوند. ارتباطشان فقط از راه فایل‌های پوشه‌ی `remote` کنار `SlideTimer.exe` است و این پوشه با اشتراک‌گذاری فایل ویندوز (پروتکل **SMB**، همان چیزی که با `\\نام-سیستم\پوشه` باز می‌کنید) در دسترس سیستم کنترل‌کننده قرار می‌گیرد:

- **فرمان‌ها:** پنجره‌ی کنترل برای هر دکمه یک فایل کوچک در `remote` می‌نویسد؛ اول با پسوند `.tmp` و بعد از کامل شدن با تغییر نام به `.req`، تا تایمر هیچ‌وقت فایل نیمه‌کاره نخواند. تایمر هر ۰٫۱ ثانیه پوشه را نگاه می‌کند، فرمان را اجرا می‌کند و فایل را پاک می‌کند. فرمانی که بیش از ۳ ثانیه در راه مانده باشد فرستاده نمی‌شود تا دیر و بی‌موقع اجرا نشود.
- **وضعیت:** تایمر دست‌کم هر ثانیه وضعیتش (حالت، زمان، مرحله‌ی هشدار، گوشه و دیده شدن) را در `remote\status.txt` می‌نویسد و پنجره‌ی کنترل آن را می‌خواند. اگر ۳ ثانیه وضعیت تازه‌ای نرسد، پنجره‌ی کنترل «ارتباط با تایمر قطع است» نشان می‌دهد و دکمه‌ها را غیرفعال می‌کند.
- **تنظیمات:** «اعمال» در تنظیمات پیشرفته فایل `settings.ini` را کنار `SlideTimer.exe` می‌نویسد و تایمر ظرف یک ثانیه آن را دوباره می‌خواند.
- پنجره‌ی کنترل همه‌ی کارهای فایل را در پس‌زمینه انجام می‌دهد، پس اگر شبکه کند شود یا قطع شود، پنجره قفل نمی‌کند. فایل اجرایی طوری ساخته شده که ویندوز آن را کامل در حافظه بارگذاری کند، پس قطع شدن شبکه پنجره‌ی کنترلی را که از پوشه‌ی شبکه اجرا شده نمی‌بندد.

فرمان معمولاً کمتر از یک ثانیه بعد روی تایمر دیده می‌شود.

### پیش‌نیازهای شبکه

- هر دو سیستم در **یک شبکه‌ی محلی** باشند (کابل، وای‌فای یا کابل مستقیم بین دو سیستم). اینترنت لازم نیست.
- نوع شبکه در ویندوز سیستم ارائه‌دهنده **Private** باشد. در شبکه‌ی Public، ویندوز اشتراک‌گذاری فایل را می‌بندد.
- اشتراک‌گذاری فایل از پورت **TCP 445** استفاده می‌کند. وقتی پوشه‌ای را در شبکه‌ی Private به اشتراک می‌گذارید، ویندوز قانون فایروال **File and Printer Sharing** را خودش فعال می‌کند. اگر فایروال یا آنتی‌ویروس دیگری دارید، این پورت باید بین دو سیستم باز باشد.
- سیستم کنترل‌کننده باید اجازه‌ی **خواندن و نوشتن** (Change) در پوشه داشته باشد: نوشتن در `remote` برای فرمان‌ها و نوشتن کنار فایل برای `settings.ini`.

### اشتراک‌گذاری پوشه

1. روی سیستم ارائه‌دهنده، روی پوشه راست‌کلیک کنید ← **Properties** ← زبانه‌ی **Sharing** ← **Advanced Sharing**.
2. **Share this folder** را بزنید، بعد **Permissions** و برای کاربری که از سیستم کنترل‌کننده وصل می‌شود، **Change** و **Read** را مجاز کنید.
3. در زبانه‌ی **Security** هم همان کاربر باید اجازه‌ی **Modify** داشته باشد.
4. روی سیستم کنترل‌کننده، در File Explorer آدرس `\\نام-سیستم-ارائه‌دهنده\نام-پوشه` (یا `\\آدرس-IP\نام-پوشه`) را باز کنید و اگر خواست، نام کاربری و رمز یک حساب سیستم ارائه‌دهنده را وارد کنید. ویندوز به‌طور پیش‌فرض اشتراک‌گذاری بدون رمز را نمی‌پذیرد.
5. `SlideTimer.exe` را از همین آدرس اجرا کنید. می‌توانید پوشه را با **Map network drive** یک حرف درایو هم بدهید.

### اگر وصل نشد

- پنجره‌ی کنترل «ارتباط با تایمر قطع است» نشان می‌دهد: تایمر روی سیستم ارائه‌دهنده اجرا نیست، یا پنجره‌ی کنترل از پوشه‌ی دیگری اجرا شده است. هر دو باید **همان** فایل در **همان** پوشه باشند.
- برای آزمایش، از سیستم کنترل‌کننده در پوشه‌ی اشتراکی یک فایل متنی بسازید و پاک کنید. اگر نشد، مشکل از اشتراک‌گذاری یا اجازه‌ی نوشتن است، نه از برنامه.
- اگر پوشه با نام سیستم باز نمی‌شود، با آدرس IP امتحان کنید و نوع شبکه را بررسی کنید.

### امنیت

هر کسی که اجازه‌ی نوشتن در این پوشه را داشته باشد می‌تواند تایمر را کنترل کند. پوشه را فقط با کاربرِ سیستم کنترل‌کننده به اشتراک بگذارید و بعد از مراسم، اشتراک را بردارید. ارتباط از طریق همان سازوکار امن اشتراک‌گذاری فایل ویندوز است و برنامه هیچ پورتی باز نمی‌کند، مگر اینکه [کنترل با مرورگر](#کنترل-با-مرورگر) را روشن کنید.

## <a name="icon-browser" id="کنترل-با-مرورگر"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/icon-browser-dark.svg"><img src="docs/ui/icon-browser-light.svg" alt=""></picture></a> کنترل با مرورگر

به‌جای پنجره‌ی کنترل یا هم‌زمان با آن، می‌توانید تایمر را از مرورگر گوشی کنترل کنید. برای این روش، پوشه‌ی اشتراکی لازم نیست.

1. در پنجره‌ی کنترل، **تنظیمات پیشرفته** و زبانه‌ی **کنترل با مرورگر** را باز کنید (پنجره‌ی کنترل را می‌توانید روی خود سیستم ارائه‌دهنده هم اجرا کنید).
2. **فعال** را بزنید، در صورت نیاز پورت را عوض کنید (پیش‌فرض 8080) و **اعمال** را بزنید.
3. اگر کادر قرمز **فایروال ویندوز** را دیدید، **اجازه در فایروال ویندوز** را بزنید. پیامی روی **سیستم ارائه‌دهنده** باز می‌شود؛ همان‌جا **OK** و بعد در پیام ویندوز **Yes** را بزنید. ویندوز تأیید مدیر سیستم را از راه دور قبول نمی‌کند، پس یک نفر باید پشت سیستم ارائه‌دهنده باشد. تا این کار انجام نشود، آدرس روی گوشی باز نمی‌شود. یک بار برای هر سیستم کافی است؛ قبل از مراسم انجامش دهید. این اجازه فقط برای همین برنامه است، در شبکه‌های Private و اگر شبکه‌ی فعلی Public باشد، در شبکه‌های Public هم.
4. QR code را با دوربین گوشی اسکن کنید یا آدرس را در مرورگر باز کنید. گوشی باید به همان شبکه وصل باشد. اگر سیستم ارائه‌دهنده چند کارت شبکه‌ی فعال داشته باشد، تعداد آدرس‌ها و نام کارت هر کدام (مثلاً Wi-Fi) نوشته می‌شود. همه‌ی آدرس‌ها هم‌زمان کار می‌کنند؛ فهرست فقط تعیین می‌کند QR code برای کدام باشد. آدرسی را انتخاب کنید که با گوشی در یک شبکه است، و اگر باز نشد، بعدی را امتحان کنید.

صفحه‌ی مرورگر همه‌ی دکمه‌های پنجره‌ی کنترل و تنظیمات پیشرفته (ظاهر، نوار پیشرفت، هشدارها و کلیدهای میانبر، با پیش‌نمایش) را دارد. چک قبل از مراسم فقط در پنجره‌ی کنترل است، و زبان و خود کنترل با مرورگر فقط از پنجره‌ی کنترل عوض می‌شوند.

**امنیت:** آدرس یک کد تصادفی دارد و بدون آن هیچ درخواستی پذیرفته نمی‌شود. هر کسی که آدرس را داشته باشد می‌تواند تایمر را کنترل کند؛ با **کد جدید** و **اعمال**، آدرس‌های قبلی از کار می‌افتند. ارتباط رمزنگاری نشده است (HTTP)، پس آن را فقط در شبکه‌ای که به آن اعتماد دارید روشن کنید، نه در وای‌فای عمومی، و پورت را روی اینترنت باز نکنید.

**اگر باز نشد:** بعضی شبکه‌های وای‌فای (مثلاً وای‌فای مهمان) ارتباط دستگاه‌ها با هم را می‌بندند. برنامه فقط فایروال خود ویندوز را بررسی می‌کند. بعضی آنتی‌ویروس‌ها فایروال جداگانه دارند و فایروال ویندوز را خاموش می‌کنند؛ در این حالت کادر سبز است، ولی ممکن است آنتی‌ویروس جلوی اتصال را بگیرد. `SlideTimer.exe` یا پورت را در تنظیمات همان آنتی‌ویروس روی سیستم ارائه‌دهنده مجاز کنید. اگر پورت را برنامه‌ی دیگری گرفته باشد، زبانه‌ی تنظیمات این را می‌نویسد.

## <a name="icon-warning" id="هشدار-ویندوز-و-امضای-دیجیتال"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/icon-warning-dark.svg"><img src="docs/ui/icon-warning-light.svg" alt=""></picture></a> هشدار ویندوز و امضای دیجیتال

فایل اجرایی فعلاً امضای دیجیتال ندارد، پس ویندوز هنگام اجرا ممکن است هشدار SmartScreen نشان دهد. برای اجرا، روی **More info** و بعد **Run anyway** بزنید.

اگر سیستم به اینترنت وصل نباشد، بررسی امنیتی ویندوز ممکن است اجرای اول را تا حدود یک دقیقه کند کند. قبل از مراسم، برنامه را یک بار روی هر دو سیستم اجرا کنید.

اگر نمی‌خواهید به فایل اجرایی اعتماد کنید، می‌توانید آن را خودتان از روی کد بسازید (بخش بعد).

## <a name="icon-build" id="ساخت-از-روی-کد"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/icon-build-dark.svg"><img src="docs/ui/icon-build-light.svg" alt=""></picture></a> ساخت از روی کد

کامپایلر C# همراه ویندوز کافی است و ابزار دیگری لازم نیست:

```powershell
powershell -ExecutionPolicy Bypass -File source\build.ps1
```

خروجی `SlideTimer.exe` در پوشه‌ی اصلی ساخته می‌شود.

فایل اجرایی بخش Releases هم با GitHub Actions روی سرورهای گیت‌هاب از روی همین کد ساخته می‌شود.

<p dir="rtl">
  <a href="https://github.com/darajoukar/PresentationTimer/actions"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/builds-fa-dark.svg"><img src="docs/ui/builds-fa-light.svg" alt="تاریخچه‌ی ساخت"></picture></a>
</p>

## <a name="icon-dedication" id="تقدیم"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/icon-dedication-dark.svg"><img src="docs/ui/icon-dedication-light.svg" alt=""></picture></a> تقدیم

تقدیم به **پروفسور سینا دوبرادران** و **تیم اجرایی همایش**، به پاس تمام زحمات و تلاش‌های شبانه‌روزی برای برگزاری بیست و نهمین همایش ملی و دهمین همایش بین المللی بهداشت محیط در بوشهر.

## <a name="icon-author" id="سازنده-و-مجوز"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/icon-author-dark.svg"><img src="docs/ui/icon-author-light.svg" alt=""></picture></a> سازنده و مجوز

طراحی و برنامه‌نویسی: **دارا جوکار**

<p dir="rtl">
  <a href="LICENSE"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/license-fa-dark.svg"><img src="docs/ui/license-fa-light.svg" alt="مجوز MIT"></picture></a>
  <a href="https://github.com/darajoukar/PresentationTimer/issues"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/report-fa-dark.svg"><img src="docs/ui/report-fa-light.svg" alt="گزارش مشکل"></picture></a>
</p>

## <a name="icon-release" id="آخرین-نسخه-۲۳۱"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/icon-release-dark.svg"><img src="docs/ui/icon-release-light.svg" alt=""></picture></a> آخرین نسخه: ۲.۳.۱

- **آیکن جدید؛** بقیه مثل نسخه‌ی ۲.۳.۰ است:
- **[نوار پیشرفت](#نوار-پیشرفت)** در لبه‌ی اسلاید، به‌جای کادر یا همراه آن، با انتخاب محل، سایز و رنگ
- **رفع اشکال:** با پررنگی ۱۰۰٪، تایمر دیده نمی‌شد.

<p dir="rtl">
  <a href="https://github.com/darajoukar/PresentationTimer/releases/tag/v2.3.1"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/download-fa-dark.svg"><img src="docs/ui/download-fa-light.svg" alt="دانلود"></picture></a>
  <a href="https://github.com/darajoukar/PresentationTimer/releases/tag/v2.3.0"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/notes-fa-dark.svg"><img src="docs/ui/notes-fa-light.svg" alt="توضیحات نسخه"></picture></a>
  <a href="https://github.com/darajoukar/PresentationTimer/releases"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/releases-fa-dark.svg"><img src="docs/ui/releases-fa-light.svg" alt="نسخه‌ها"></picture></a>
</p>

</div>

---

<p align="center"><img src="docs/header-en.png" alt="Presentation Timer: the remaining time on a slide, and the same time on a phone's control page"></p>

# Presentation Timer

<p align="center">
<a href="https://github.com/darajoukar/PresentationTimer/actions/workflows/build.yml"><img src="https://github.com/darajoukar/PresentationTimer/actions/workflows/build.yml/badge.svg" alt="Build"></a>
<a href="https://github.com/darajoukar/PresentationTimer/releases/latest"><img src="https://img.shields.io/github/v/release/darajoukar/PresentationTimer" alt="Release"></a>
<a href="https://github.com/darajoukar/PresentationTimer/releases"><img src="https://img.shields.io/github/downloads/darajoukar/PresentationTimer/total" alt="Downloads"></a>
</p>

A silent, minimal countdown timer that stays on top of a PowerPoint slide show and can be controlled from another computer on the network.

<p align="center">
  <a href="https://github.com/darajoukar/PresentationTimer/releases/latest/download/SlideTimer.exe"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/download-dark.svg"><img src="docs/ui/download-light.svg" alt="Download"></picture></a>
  <a href="https://github.com/darajoukar/PresentationTimer/releases"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/releases-dark.svg"><img src="docs/ui/releases-light.svg" alt="Releases"></picture></a>
  <a href="https://github.com/darajoukar/PresentationTimer/issues"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/report-dark.svg"><img src="docs/ui/report-light.svg" alt="Report a problem"></picture></a>
  <a href="#تایمر-ارائه"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/to-fa-dark.svg"><img src="docs/ui/to-fa-light.svg" alt="فارسی"></picture></a>
</p>

<p align="center">
  <a name="chip-windows-pt"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/chip-windows-pt-dark.svg"><img src="docs/ui/chip-windows-pt-light.svg" alt="Windows"></picture></a>
  <a name="chip-powerpoint"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/chip-powerpoint-dark.svg"><img src="docs/ui/chip-powerpoint-light.svg" alt="PowerPoint"></picture></a>
  <a name="chip-csharp"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/chip-csharp-dark.svg"><img src="docs/ui/chip-csharp-light.svg" alt="C#"></picture></a>
  <a name="chip-dotnet"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/chip-dotnet-dark.svg"><img src="docs/ui/chip-dotnet-light.svg" alt=".NET Framework"></picture></a>
  <a name="chip-lan"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/chip-lan-dark.svg"><img src="docs/ui/chip-lan-light.svg" alt="Local network"></picture></a>
</p>

<p align="center"><img src="docs/timer.gif" width="800" alt="The timer in a corner of the slide show: white in the last minute, red with a negative count when time is up"></p>

<p align="center"><img src="docs/control-en.png" width="300" alt="The control window"> <img src="docs/settings-en.png" width="560" alt="Advanced settings"></p>

<p align="center"><img src="docs/web-en.png" width="300" alt="The control page in a phone browser"><br>Control from a phone's browser</p>

## <a name="icon-story" id="the-story"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/icon-story-dark.svg"><img src="docs/ui/icon-story-light.svg" alt=""></picture></a> The story

This program was made for the **29th National and 10th International Conference on Environmental Health**, held in Bushehr, Iran, on 15–17 December 2026 (24–26 Azar 1405).

One laptop was used for every talk, and all talks were PowerPoint presentations. Speakers needed to see their remaining time, with a timer that:

- shows on the slides themselves, but stays small and out of the way;
- makes no sound and signals the end of time visually;
- needs no change to the speakers' PowerPoint files;
- is controlled from a second computer, so the support team can set and start each speaker's timer without touching the presentation laptop.

It was used throughout the conference and worked without problems.

## <a name="icon-features" id="features"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/icon-features-dark.svg"><img src="docs/ui/icon-features-light.svg" alt=""></picture></a> Features

- White-on-black countdown in a corner of the slide show, always above PowerPoint
- 5, 10 or 15 minutes, or any length from 1 to 180 minutes
- Last minute: colors invert (white background, black digits)
- Time is up: the background turns red and the timer counts into negative time (`-00:01`, `-00:02`, ...) until stopped
- Silent; never takes focus from PowerPoint or blocks clicks and presentation clickers
- Follows the monitor the slide show is on (for example the projector)
- Any of the four corners; can be hidden
- Remote control over the local network through Windows file sharing (SMB) alone: no server to install, no new port to open, no internet ([details](#network-connection))
- Control from the browser of a phone, tablet or any computer on the same network, with nothing to install ([details](#browser-control)); off by default
- Keyboard shortcuts on the presentation computer as a backup
- A single executable, nothing to install
- Stopwatch (counts up)
- Add or take a minute during a talk, without stopping the timer
- [Pre-event check](#pre-event-check): shared folder, timer response, version, displays, slide show and power, plus a test of the colors on screen
- Progress bar (optional): a thin bar along an edge of the slide, instead of the box or with it ([details](#progress-bar))
- Dim until the warning (optional): the timer dims 5 seconds after the start and returns at the first warning
- Advanced settings (control window menu): size, ratio, distance from the edges, rounded corners, border, opacity, font, time format and which display; colors; up to three warning stages (in minutes or percent of the length) and time-up, each with its own colors and pulse (blink or fade); and your own hotkeys. The defaults look exactly like version 1
- English and Persian interface: chosen from Windows (or an installed Persian keyboard) and switched with the English / فارسی menu item

## <a name="icon-requirements" id="requirements"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/icon-requirements-dark.svg"><img src="docs/ui/icon-requirements-light.svg" alt=""></picture></a> Requirements

- Windows 10 or 11 (uses the built-in .NET Framework 4)
- PowerPoint

## <a name="icon-setup" id="setup"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/icon-setup-dark.svg"><img src="docs/ui/icon-setup-light.svg" alt=""></picture></a> Setup

1. Download `SlideTimer.exe` from [Releases](../../releases).
2. Put it in a folder on the **presentation computer** and share that folder with the **control computer**. The control computer needs write access to it (see [Network connection](#network-connection)).
3. On the presentation computer, run it and choose **Timer**.
4. On the control computer, run **the same file from the network share** and choose **Control window**. Do not copy it to the control computer: the two sides talk through the `remote` folder next to the file.

Without a second computer, step 3 is enough; use the keyboard shortcuts.

The language and the advanced settings are saved in `settings.ini` next to the program. Both computers run the file from the same folder, so they share it: after **Apply** in the control window, the timer shows the change within a second. To carry the same look to another computer, copy `settings.ini` next to the program there. **Reset to defaults** brings back the version 1 look.

Both computers must run the same version; version 2.2 does not work with earlier ones. The control window says so if the timer is a different version; an older control window shows "No connection to the timer" with a newer timer.

### For each talk

Choose the length, press Start when the speaker begins, Stop at the end, then choose the next speaker's length.

While the timer runs, the length buttons and Reset are locked so a stray click cannot wipe a speaker's time.

If a speaker's time changes during the talk, press **+1 minute** or **−1 minute**. The change is shown beside the state. −1 is off when one minute or less remains, so the timer never turns red by surprise. Reset returns to the original length. These buttons do not work with the stopwatch.

If the network drops, the timer keeps counting on the presentation computer and the control window reconnects by itself.

### Pre-event check

Choose **Pre-event check** in the control window's menu. It checks write access to the folder, how fast the timer answers, that both sides run the same version, the number of displays, whether a slide show is open, and whether the presentation computer is on mains power, and says how to fix each problem.

**Test on screen** shows the normal look, the enabled warnings and time-up on the slides for 2 seconds each, so you can judge the colors on the projector. It is off while the timer runs.

### Progress bar

In **Advanced settings**, on the **Progress bar** tab, choose whether the timer shows as a **box** (the default), a **bar**, or a **box and bar**. The bar's position (top, bottom, left or right), thickness, length and colors (normal, each warning, time-up and the track) are set separately.

The bar gets shorter as time passes and turns full and red when time is up. The opacity, the warnings' pulse and dimming apply to it too. The stopwatch has no total length, so it always uses the box.

### Keyboard shortcuts (presentation computer)

The defaults; change them in Advanced settings.

| Keys | Action |
|---|---|
| <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>1</kbd> / <kbd>2</kbd> / <kbd>3</kbd> | 5 / 10 / 15 minutes |
| <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>S</kbd> | Start / stop |
| <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>↑</kbd> / <kbd>↓</kbd> | One minute more / less |
| <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>R</kbd> | Reset |
| <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>C</kbd> | Next corner |
| <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>H</kbd> | Hide / show |
| <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>Q</kbd> | Close the timer |

## <a name="icon-network" id="network-connection"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/icon-network-dark.svg"><img src="docs/ui/icon-network-light.svg" alt=""></picture></a> Network connection

### How it works

The two programs never connect to each other directly. They talk only through files in the `remote` folder next to `SlideTimer.exe`, and the control computer reaches that folder through Windows file sharing (the **SMB** protocol, what you open with `\\computer-name\folder`):

- **Commands:** for each button, the control window writes a small file into `remote`: first as `.tmp`, then renamed to `.req` once complete, so the timer never reads a half-written file. The timer checks the folder every 0.1 s, runs the command and deletes the file. A command that could not be delivered within 3 seconds is dropped, so it never runs late.
- **Status:** at least once a second the timer writes its state (running or not, time, warning stage, corner, visible) to `remote\status.txt`, and the control window reads it. With no fresh status for 3 seconds, the control window shows "No connection to the timer" and disables its buttons.
- **Settings:** **Apply** in Advanced settings writes `settings.ini` next to `SlideTimer.exe`; the timer reloads it within a second.
- The control window does all file access in the background, so a slow or dropped network never freezes it. The executable is built so that Windows loads it fully into memory, so losing the network does not close a control window started from the share.

A command usually shows on the timer in under a second.

### Network requirements

- Both computers on the **same local network** (wired, Wi-Fi, or a direct cable between them). No internet needed.
- The presentation computer's network set to **Private** in Windows. On a Public network, Windows blocks file sharing.
- File sharing uses **TCP port 445**. When you share a folder on a Private network, Windows turns on its **File and Printer Sharing** firewall rule by itself. With another firewall or antivirus, that port must be open between the two computers.
- The control computer needs **read and write** (Change) access to the folder: write in `remote` for commands, and next to the file for `settings.ini`.

### Sharing the folder

1. On the presentation computer, right-click the folder, then **Properties**, **Sharing** tab, **Advanced Sharing**.
2. Tick **Share this folder**, open **Permissions**, and allow **Change** and **Read** for the user who connects from the control computer.
3. On the **Security** tab, give the same user **Modify**.
4. On the control computer, open `\\presentation-computer-name\folder-name` (or `\\IP-address\folder-name`) in File Explorer and, if asked, sign in with a user name and password of an account on the presentation computer. By default Windows does not allow sharing without a password.
5. Run `SlideTimer.exe` from that address. You can also give the folder a drive letter with **Map network drive**.

### If it does not connect

- The control window shows "No connection to the timer": the timer is not running on the presentation computer, or the control window was started from a different folder. Both must be **the same** file in **the same** folder.
- To test, create and delete a text file in the shared folder from the control computer. If that fails, the problem is the share or its permissions, not the program.
- If the folder does not open by computer name, try the IP address and check the network type.

### Security

Anyone with write access to this folder can control the timer. Share it only with the control computer's user and remove the share after the event. Everything goes through Windows' own file sharing; the program opens no port of its own unless you turn on [browser control](#browser-control).

## <a name="icon-browser" id="browser-control"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/icon-browser-dark.svg"><img src="docs/ui/icon-browser-light.svg" alt=""></picture></a> Browser control

Instead of the control window, or along with it, you can control the timer from a phone's browser. This way needs no shared folder.

1. In the control window, open **Advanced settings** and the **Browser control** tab (the control window can also run on the presentation computer itself).
2. Tick **On**, change the port if needed (8080 by default) and press **Apply**.
3. If you see the red **Windows Firewall** box, press **Allow in Windows Firewall**. A message opens on the **presentation computer**: press **OK** there, then **Yes** in Windows' own question. Windows does not accept the administrator's approval remotely, so someone must be at the presentation computer. Until then the address does not open on a phone. Once per computer is enough; do it before the event. The permission is for this program only, on private networks, and on public ones too if the current network is public.
4. Scan the QR code with the phone's camera, or open the address in a browser. The phone must be on the same network. If the presentation computer has several active network adapters, the tab shows how many addresses there are and the adapter of each (such as Wi-Fi). All of them work at the same time; the list only chooses which one the QR code is for. Choose the one on the phone's network, and if it does not open, try the next.

The page has every button of the control window and the advanced settings (appearance, progress bar, warnings and hotkeys, with a preview). The pre-event check is only in the control window, and the language and browser control itself can only be changed from the control window.

**Security:** the address contains a random key, and nothing is accepted without it. Anyone who has the address can control the timer; **New key** and **Apply** make old addresses stop working. The connection is not encrypted (HTTP), so turn it on only on a network you trust, not on public Wi-Fi, and do not open the port to the internet.

**If it does not open:** some Wi-Fi networks, such as guest Wi-Fi, block devices from reaching each other. The program checks only Windows' own firewall. Some antivirus programs have their own firewall and turn Windows Firewall off; the box is then green, but the antivirus may still block the connection. Allow `SlideTimer.exe` or the port in that antivirus' settings on the presentation computer. If another program has taken the port, the settings tab says so.

## <a name="icon-warning" id="windows-warning-and-code-signing"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/icon-warning-dark.svg"><img src="docs/ui/icon-warning-light.svg" alt=""></picture></a> Windows warning and code signing

The executable is not code-signed yet, so Windows SmartScreen may warn you. Click **More info**, then **Run anyway**.

Without an internet connection, Windows' security check can delay the first start by up to about a minute. Run the program once on both computers before the event.

If you prefer not to trust the executable, build it yourself from source.

## <a name="icon-build" id="building-from-source"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/icon-build-dark.svg"><img src="docs/ui/icon-build-light.svg" alt=""></picture></a> Building from source

The C# compiler that ships with Windows is all you need:

```powershell
powershell -ExecutionPolicy Bypass -File source\build.ps1
```

This writes `SlideTimer.exe` to the repository root.

The executable in Releases is built from this source by GitHub Actions on GitHub's servers.

<a href="https://github.com/darajoukar/PresentationTimer/actions"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/builds-dark.svg"><img src="docs/ui/builds-light.svg" alt="Build history"></picture></a>

## <a name="icon-dedication" id="dedication"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/icon-dedication-dark.svg"><img src="docs/ui/icon-dedication-light.svg" alt=""></picture></a> Dedication

Dedicated to **Professor Sina Dobaradaran** and **the conference's executive team**, in recognition of all their hard work and tireless, round-the-clock efforts to organize the 29th National and 10th International Conference on Environmental Health in Bushehr.

## <a name="icon-author" id="author-and-license"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/icon-author-dark.svg"><img src="docs/ui/icon-author-light.svg" alt=""></picture></a> Author and license

Designed and developed by **Dara Joukar**.

<a href="LICENSE"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/license-dark.svg"><img src="docs/ui/license-light.svg" alt="MIT License"></picture></a>
<a href="SECURITY.md"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/security-dark.svg"><img src="docs/ui/security-light.svg" alt="Security policy"></picture></a>
<a href="https://github.com/darajoukar/PresentationTimer/issues"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/report-dark.svg"><img src="docs/ui/report-light.svg" alt="Report a problem"></picture></a>

## <a name="icon-release" id="latest-release-231"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/icon-release-dark.svg"><img src="docs/ui/icon-release-light.svg" alt=""></picture></a> Latest release: 2.3.1

- **New icon;** the rest is the same as 2.3.0:
- **[Progress bar](#progress-bar)** along an edge of the slide, instead of the box or with it, with its own position, size and colors
- **Fixed:** with the opacity at 100%, the timer was invisible.

<a href="https://github.com/darajoukar/PresentationTimer/releases/tag/v2.3.1"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/download-dark.svg"><img src="docs/ui/download-light.svg" alt="Download"></picture></a>
<a href="https://github.com/darajoukar/PresentationTimer/releases/tag/v2.3.0"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/notes-dark.svg"><img src="docs/ui/notes-light.svg" alt="Release notes"></picture></a>
<a href="https://github.com/darajoukar/PresentationTimer/releases"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/ui/releases-dark.svg"><img src="docs/ui/releases-light.svg" alt="Releases"></picture></a>
