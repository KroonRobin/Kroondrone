using KroonDrone.Web.Data;
using KroonDrone.Web.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KroonDrone.Web.Pages;

public class ServicesModel(AppDbContext db) : PageModel
{
    public List<Post> Items { get; private set; } = [];

    // Runs when someone opens /services: get all published services, oldest first
    public async Task OnGetAsync()
    {
        Items = await db.Posts
            .AsNoTracking()
            .Where(p => p.IsPublished && p.IsService)
            .OrderBy(p => p.CreatedAt)
            .ToListAsync();
    }
}