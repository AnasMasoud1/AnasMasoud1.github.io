using AnasPortfolio.Models;
using AnasPortfolio.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AnasPortfolio.Pages;

public class NotFoundModel(ContentStore store) : PageModel
{
    public string BasePath => store.Site.BasePath;
    public IReadOnlyList<PageContent> Languages => [store.Page("en"), store.Page("ar")];
}
