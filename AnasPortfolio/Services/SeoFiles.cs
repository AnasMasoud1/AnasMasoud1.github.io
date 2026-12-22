using System.Xml.Linq;
using AnasPortfolio.Models;

namespace AnasPortfolio.Services;

public static class SeoFiles
{
    public static string Sitemap(SiteSettings site)
    {
        XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
        XNamespace xhtml = "http://www.w3.org/1999/xhtml";
        var pages = new[] { (Lang: "en", Url: site.PublicUrl + "/"), (Lang: "ar", Url: site.PublicUrl + "/ar/") };

        var urls = pages.Select(page => new XElement(ns + "url",
            new XElement(ns + "loc", page.Url),
            pages.Select(other => new XElement(xhtml + "link",
                new XAttribute("rel", "alternate"),
                new XAttribute("hreflang", other.Lang),
                new XAttribute("href", other.Url)))));

        var root = new XElement(ns + "urlset", new XAttribute(XNamespace.Xmlns + "xhtml", xhtml), urls);
        return "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + root;
    }

    public static string Robots(SiteSettings site) =>
        $"User-agent: *\nAllow: /\n\nSitemap: {site.PublicUrl}/sitemap.xml\n";
}
