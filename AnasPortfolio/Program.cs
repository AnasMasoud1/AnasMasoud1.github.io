using System.Text.Encodings.Web;
using System.Text.Unicode;
using AnasPortfolio.Services;
using Microsoft.Extensions.WebEncoders;

// Normal run:   F5 in Visual Studio, or "dotnet run"
// Static files: dotnet run -- export <output folder> <public site address>
var export = args is ["export", ..];
var publicUrl = export && args.Length > 2 ? args[2] : null;

var builder = WebApplication.CreateBuilder(export ? [] : args);
builder.Services.AddRazorPages();
builder.Services.AddSingleton(sp =>
    new ContentStore(sp.GetRequiredService<IWebHostEnvironment>(), publicUrl));

// Keep Arabic readable in the page source instead of turning it into &#x...; codes.
builder.Services.Configure<WebEncoderOptions>(o =>
    o.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

if (export)
{
    builder.WebHost.UseSetting("urls", "http://127.0.0.1:0");
}

var app = builder.Build();

app.UseStatusCodePagesWithReExecute("/404.html");
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();
app.MapGet("/sitemap.xml", (ContentStore store) => Results.Text(SeoFiles.Sitemap(store.Site), "application/xml"));
app.MapGet("/robots.txt", (ContentStore store) => Results.Text(SeoFiles.Robots(store.Site), "text/plain"));

if (export)
{
    await StaticExporter.RunAsync(app, args.Length > 1 ? args[1] : "dist");
}
else
{
    app.Run();
}
