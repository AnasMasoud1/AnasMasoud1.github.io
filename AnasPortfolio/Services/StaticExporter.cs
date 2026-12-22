namespace AnasPortfolio.Services;

/// <summary>
/// Turns the site into plain files that any free static host can serve:
/// starts the app on a private port, saves each page, then copies wwwroot next to them.
/// </summary>
public static class StaticExporter
{
    private static readonly (string Url, string File)[] Pages =
    [
        ("/", "index.html"),
        ("/ar/", "ar/index.html"),
        ("/404.html", "404.html"),
        ("/sitemap.xml", "sitemap.xml"),
        ("/robots.txt", "robots.txt"),
    ];

    public static async Task RunAsync(WebApplication app, string outputFolder)
    {
        var output = Path.GetFullPath(outputFolder);
        Directory.CreateDirectory(output);

        await app.StartAsync();
        try
        {
            using var client = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
            foreach (var (url, file) in Pages)
            {
                await WriteAsync(Path.Combine(output, file), await client.GetStringAsync(url));
            }
        }
        finally
        {
            await app.StopAsync();
        }

        var source = app.Environment.WebRootPath;
        foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            var target = Path.Combine(output, Path.GetRelativePath(source, file));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(file, target, overwrite: true);
        }

        // Tells GitHub Pages to serve the files exactly as they are.
        await WriteAsync(Path.Combine(output, ".nojekyll"), "");
        Console.WriteLine($"Site exported to {output}");
    }

    private static async Task WriteAsync(string path, string text)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await File.WriteAllTextAsync(path, text);
    }
}
