using KroonDrone.Web.Data;
using KroonDrone.Web.Models;
using KroonDrone.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KroonDrone.Web.Pages.Admin;

public class BewerkenModel(AppDbContext db) : PageModel
{
    // Filled with what was typed in the form
    [BindProperty]
    public PostInput Input { get; set; } = new();

    // No id in the URL = a new post
    [BindProperty(SupportsGet = true)]
    public int? Id { get; set; }
    public bool ShowPreview { get; private set; }

    public async Task<IActionResult> OnGetAsync()
    {
        if (Id is null) return Page();

        var post = await db.Posts.FindAsync(Id);
        if (post is null) return NotFound();

        Input = new PostInput
        {
            Title = post.Title,
            Summary = post.Summary,
            Tags = post.Tags,
            BodyMarkdown = post.BodyMarkdown,
            IsPublished = post.IsPublished
        };
        return Page();
    }

    // The button "Opslaan"
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        Post? post;
        if (Id is null)
        {
            // The URL is made once, so links to a post keep working when its title changes
            post = new Post { Slug = await FreeSlugAsync(Input.Title) };
            db.Posts.Add(post);
        }
        else
        {
            post = await db.Posts.FindAsync(Id);
            if (post is null) return NotFound();
        }

        post.Title = Input.Title;
        post.Summary = Input.Summary;
        post.Tags = Input.Tags;
        post.BodyMarkdown = Input.BodyMarkdown;
        post.IsPublished = Input.IsPublished;
        post.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        TempData["Message"] = $"\"{post.Title}\" is opgeslagen.";
        return RedirectToPage("/Admin/Index");
    }

    // The button "Voorbeeld": shows the text, saves nothing
    public IActionResult OnPostPreview()
    {
        ShowPreview = ModelState.IsValid;
        return Page();
    }

    // Two posts can't have the same URL, so the second one gets -2, the third one -3
    private async Task<string> FreeSlugAsync(string title)
    {
        var start = SlugMaker.FromTitle(title);
        var slug = start;

        for (var number = 2; await db.Posts.AnyAsync(p => p.Slug == slug); number++)
        {
            slug = $"{start}-{number}";
        }
        return slug;
    }
}