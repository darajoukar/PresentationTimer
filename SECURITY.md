# Security Policy

## Supported versions

Security fixes go into the [latest release](https://github.com/darajoukar/PresentationTimer/releases/latest) only. Please check that the problem still exists there before you report it.

## Reporting a vulnerability

Please do not open a public issue for a security problem. Email [dara.joukar@gmail.com](mailto:dara.joukar@gmail.com?subject=Security%3A%20PresentationTimer) instead, in English or Persian, and include:

- the version and your Windows version
- the steps to reproduce it, or a proof of concept
- what an attacker could do with it

Please give me time to publish a fix before you share the details. If you would like credit, tell me which name to use in the release notes.

## Scope

Of particular interest:

- controlling the timer or changing its settings from the browser page without the access key
- running code or reaching other files through the shared folder, the `remote` commands or the browser page

Known and intended:

- anyone with write access to the shared folder can control the timer, so share it only with the people who need it
- browser control is off by default and uses plain HTTP, so turn it on only on a network you trust

<div dir="rtl">

## گزارش مشکل امنیتی

لطفاً مشکل امنیتی را در Issue عمومی ننویسید. نسخه، مراحل بازتولید و اثر آن را به ایمیل بالا بفرستید و پیش از انتشار جزئیات، برای آماده شدن اصلاحیه فرصت بدهید.

</div>
