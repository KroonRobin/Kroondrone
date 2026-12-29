using KroonDrone.Web.Data;
using KroonDrone.Web.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KroonDrone.Web.Pages.Admin;

public class IndexModel(AppDbContext db) : PageModel
{
    public List<Post> Posts { get; private set; } = [];

    // All posts, drafts too, newest first
    public async Task OnGetAsync()
    {
        Posts = await db.Posts
            .AsNoTracking()
            .Where(p => !p.IsService)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }
}