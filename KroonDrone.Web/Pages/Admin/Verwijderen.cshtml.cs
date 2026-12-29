using KroonDrone.Web.Data;
using KroonDrone.Web.Services;
using KroonDrone.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KroonDrone.Web.Pages.Admin;

public class VerwijderenModel(AppDbContext db, PhotoStore photos) : PageModel
{
    public Post Post { get; private set; } = null!;

    // Opening the page only asks the question
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var post = await db.Posts.FindAsync(id);
        // A service can't be deleted
        if (post is null || post.IsService) return NotFound();

        Post = post;
        return Page();
    }

    // Only the button really deletes the post
    public async Task<IActionResult> OnPostAsync(int id)
    {
        var post = await db.Posts.FindAsync(id);
        // A service can't be deleted
        if (post is null || post.IsService) return NotFound();

        db.Posts.Remove(post);
        await db.SaveChangesAsync();

        photos.Delete(post.CoverImagePath);

        TempData["Message"] = $"\"{post.Title}\" is verwijderd.";
        return RedirectToPage("/Admin/Index");
    }
}