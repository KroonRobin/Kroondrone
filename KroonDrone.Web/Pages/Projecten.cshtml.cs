using KroonDrone.Web.Data;
using KroonDrone.Web.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KroonDrone.Web.Pages;

public class ProjectenModel(AppDbContext db) : PageModel
{
    public List<Post> Posts { get; private set; } = [];

    // Runs when someone opens /projecten: get all published posts, newest first
    public async Task OnGetAsync()
    {
        Posts = await db.Posts
            .AsNoTracking()
            .Where(p => p.IsPublished && !p.IsService)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }
}
