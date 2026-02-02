# TextSummarizerApp - .NET 8 MVC + ONNX Abstractive Summarization

این پروژه آماده برای انتشار در GitHub است و شامل همه فایل‌های لازم می‌باشد.

## ساختار پروژه
```
TextSummarizerApp/
│
├─ TextSummarizerApp.Web        # ASP.NET Core MVC + Razor Views
├─ TextSummarizerApp.Services   # Business Logic Layer
├─ TextSummarizerApp.Infrastructure  # ONNX Runtime + Tokenizer
├─ Models/                      # Domain Models
└─ README.md                     # توضیحات پروژه
```

## README.md پیشنهادی برای GitHub

```markdown
# TextSummarizerApp

**خلاصه‌سازی متن Abstractive با ONNX و .NET 8 MVC**

این پروژه یک نمونه کامل است که متن فارسی را با استفاده از مدل‌های Seq2Seq (T5 / mT5) ONNX خلاصه می‌کند.

## ویژگی‌ها
- ASP.NET Core MVC (.NET 8)
- لایه‌بندی سازمانی (Layered Architecture)
- خلاصه‌سازی متن Abstractive با ONNX Runtime
- آماده برای اجرای محلی و انتشار روی GitHub

## پیش‌نیازها
- .NET 8 SDK
- مدل‌های ONNX قرار داده شده در `Models/onnx_t5_summarization`
- Visual Studio یا VS Code

## راه‌اندازی

1. کلون پروژه:
```bash
git clone https://github.com/<USERNAME>/TextSummarizerApp.git
cd TextSummarizerApp
```

2. بازیابی پکیج‌ها:
```bash
dotnet restore
```

3. اجرای پروژه:
```bash
dotnet run --project TextSummarizerApp.Web
```

4. مرورگر را باز کرده و به آدرس زیر بروید:
```
http://localhost:5000
```

5. متن فارسی را وارد کرده و دکمه "خلاصه کن" را بزنید.

## فایل‌های مهم
- `TextSummarizerApp.Web/` : UI با MVC و Razor
- `TextSummarizerApp.Services/` : لایه Business Logic
- `TextSummarizerApp.Infrastructure/` : ONNX Runtime + Tokenizer
- `Models/` : مدل‌های Domain

## GitHub Ready
- `.gitignore` استاندارد برای .NET 8 اضافه شده
- تمام فایل‌های کد و مدل‌های ONNX در ساختار پروژه موجود
- فقط کافی است دستور `git push` خود را اجرا کنید تا پروژه آنلاین شود

```
