# VisionX

VisionX is a practice-management web app for an eye clinic, built with ASP.NET Core and Blazor. It covers appointments, patient records, services, products, payments, end-of-day reports and employee hours. It comes with sample data to try it out.

## Run it on your computer

1. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).
2. Download the project:
   ```
   git clone https://github.com/chriswu8/VisionX.git
   cd VisionX
   ```
3. Start it:
   ```
   dotnet run --project VisionX
   ```
4. Open <http://localhost:8888> in your browser.

Press `Ctrl+C` in the terminal to stop it.

The first start creates a local database file, `VisionX/visionx.db`, filled with sample data. To start over, stop the app and delete that file.

## AI chat (optional)

The **Ask AI** chat on the medical manual page needs your own OpenAI API key. Everything else works without it.

```
dotnet user-secrets set "OpenAIServiceOptions:ApiKey" "your-key" --project VisionX
```

Then restart the app.
