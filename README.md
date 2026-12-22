# Anas Masoud: portfolio

Bilingual (English and Arabic) portfolio site built with ASP.NET Core Razor Pages on .NET 10.

- All text lives in JSON files under `AnasPortfolio/Content`, one per language.
- The app runs as a normal ASP.NET Core site during development.
- For publishing, it exports itself to static files, so it can be hosted for free. GitHub Actions does this on every push.
- No JavaScript framework: one stylesheet and one small script.

## Run

Open `AnasPortfolio.sln` in Visual Studio and press F5, or:

```
cd AnasPortfolio
dotnet run
```

## Export static files

```
cd AnasPortfolio
dotnet run --no-launch-profile -- export ../dist https://example.com
```

The Arabic guide for editing and publishing is in [docs/GUIDE-AR.md](docs/GUIDE-AR.md).

The Readex Pro font is included under the SIL Open Font License (`wwwroot/fonts/OFL.txt`).
