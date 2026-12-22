using System.Text.Json;
using AnasPortfolio.Models;

namespace AnasPortfolio.Services;

/// <summary>
/// Reads the site text from the Content folder. Files are read on every request,
/// so saving a JSON file and refreshing the browser is enough to see a change.
/// </summary>
public class ContentStore(IWebHostEnvironment environment, string? publicUrl)
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    public SiteSettings Site
    {
        get
        {
            var site = Read<SiteSettings>("site.json");
            var cv = Path.Combine(environment.WebRootPath, "files", site.CvFile);
            site = site with { PublicUrl = site.PublicUrl.TrimEnd('/'), HasCv = File.Exists(cv) };

            // While developing, links stay at the root. An export uses the real address.
            if (publicUrl is null)
            {
                return site;
            }

            var url = publicUrl.TrimEnd('/');
            return site with { PublicUrl = url, BasePath = new Uri(url).AbsolutePath.TrimEnd('/') };
        }
    }

    public PageContent Page(string language) => Read<PageContent>(language == "ar" ? "ar.json" : "en.json");

    private T Read<T>(string file)
    {
        var path = Path.Combine(environment.ContentRootPath, "Content", file);
        try
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(path), Options)
                   ?? throw new InvalidOperationException($"Content/{file} is empty.");
        }
        catch (JsonException e)
        {
            throw new InvalidOperationException($"Content/{file} has a mistake: {e.Message}", e);
        }
    }
}
