using KroonDrone.Web.Data;
using KroonDrone.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KroonDrone.Web.Pages;

public class ServiceModel(AppDbContext db) : PageModel
{
    public Post Post { get; private set; } = null!;
    public List<Post> Others { get; private set; } = [];

    // slug comes from the URL: /services/{slug}
    public async Task<IActionResult> OnGetAsync(string slug)
    {
        var services = await db.Posts
            .AsNoTracking()
            .Where(p => p.IsPublished && p.IsService)
            .OrderBy(p => p.CreatedAt)
            .ToListAsync();

        // Unknown service or a draft: 404
        var post = services.FirstOrDefault(p => p.Slug == slug);
        if (post is null) return NotFound();

        Post = post;
        Others = services.Where(p => p.Id != post.Id).ToList();
        return Page();
    }
}
