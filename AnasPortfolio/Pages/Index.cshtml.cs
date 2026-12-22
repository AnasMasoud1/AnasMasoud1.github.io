using System.Text.Json;
using AnasPortfolio.Models;
using AnasPortfolio.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AnasPortfolio.Pages;

public class IndexModel(ContentStore store) : PageModel
{
    public PageContent Text { get; private set; } = null!;
    public SiteSettings Site { get; private set; } = null!;

    /// <summary>Address of this language's page and of the other one, e.g. "/" and "/ar/".</summary>
    public string Home => PathFor(Text.Lang);
    public string OtherHome => PathFor(Text.Nav.OtherLanguageCode);

    public void OnGet(string? lang)
    {
        Text = store.Page(lang ?? "en");
        Site = store.Site;
    }

    public string PathFor(string language) => Site.BasePath + (language == "ar" ? "/ar/" : "/");
    public string UrlFor(string language) => Site.PublicUrl + (language == "ar" ? "/ar/" : "/");
    public string Asset(string path) => $"{Site.BasePath}/{path}";

    /// <summary>Text the browser script needs for the form and the map demo.</summary>
    public string ScriptData => JsonSerializer.Serialize(new
    {
        accessKey = Site.Web3FormsAccessKey,
        email = Site.Email,
        whatsApp = Site.WhatsApp,
        messages = Text.Form.Messages,
        unit = Text.Projects.Featured.Demo.Unit,
        result = Text.Projects.Featured.Demo.Result,
    }, JsonSerializerOptions.Web);

    /// <summary>Structured data that helps search engines understand who the page is about.</summary>
    public string PersonData => JsonSerializer.Serialize(new Dictionary<string, object>
    {
        ["@context"] = "https://schema.org",
        ["@type"] = "Person",
        ["name"] = Text.Hero.Name,
        ["jobTitle"] = Text.Meta.JobTitle,
        ["url"] = UrlFor(Text.Lang),
        ["image"] = Site.PublicUrl + "/images/anas-masoud-864.webp",
        ["address"] = new Dictionary<string, string>
        {
            ["@type"] = "PostalAddress",
            ["addressLocality"] = "Riyadh",
            ["addressCountry"] = "SA",
        },
        ["sameAs"] = new[] { Site.LinkedIn, Site.GitHub },
    });
}
