using KroonDrone.Web.Data;
using KroonDrone.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KroonDrone.Web.Pages;

public class ProjectModel(AppDbContext db) : PageModel
{
    public Post Post { get; private set; } = null!;

    // slug comes from the URL: /projecten/{slug}
    public async Task<IActionResult> OnGetAsync(string slug)
    {
        var post = await db.Posts
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Slug == slug && p.IsPublished && !p.IsService);

        // Unknown post or a draft: 404
        if (post is null) return NotFound();

        Post = post;
        return Page();
    }
}
