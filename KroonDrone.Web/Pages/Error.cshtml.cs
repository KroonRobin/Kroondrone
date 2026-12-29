using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KroonDrone.Web.Pages;

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
[IgnoreAntiforgeryToken]
public class ErrorModel : PageModel
{
    // The number of the error, for example 404. Comes from the line in Program.cs
    [BindProperty(SupportsGet = true)]
    public int? Code { get; set; }

    public bool NotFoundError => Code == 404;
}