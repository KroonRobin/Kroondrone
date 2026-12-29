using KroonDrone.Web.Data;
using KroonDrone.Web.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KroonDrone.Web.Pages.Admin;

public class ServicesModel(AppDbContext db) : PageModel
{
    public List<Post> Posts { get; private set; } = [];

    // All services, in the same order as on the site
    public async Task OnGetAsync()
    {
        Posts = await db.Posts
            .AsNoTracking()
            .Where(p => p.IsService)
            .OrderBy(p => p.CreatedAt)
            .ToListAsync();
    }
}