using KroonDrone.Web.Data;
using KroonDrone.Web.Models;
using KroonDrone.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KroonDrone.Web.Pages.Admin;

// Let bigger files through, so we can show our own message instead of an error page
[RequestSizeLimit(100 * 1024 * 1024)]
public class BewerkenModel(AppDbContext db, PhotoStore photos) : PageModel
{
    // Filled with what was typed in the form
    [BindProperty]
    public PostInput Input { get; set; } = new();

    // No id in the URL = a new post
    [BindProperty(SupportsGet = true)]
    public int? Id { get; set; }


    // true = a service, false = a project. Always read from the database, never from the form
    public bool IsService { get; private set; }

    // The list to go back to
    public string ListPage => IsService ? "/Admin/Services" : "/Admin/Index";

    // The chosen file, empty when no new photo was picked
    [BindProperty]
    public IFormFile? Photo { get; set; }

    [BindProperty]
    public bool RemovePhoto { get; set; }

    // The photo the post has now
    public string? CurrentPhoto { get; private set; }
    public bool ShowPreview { get; private set; }

    // The photo in the preview: a path, or the photo itself as text
    public string? PreviewPhoto { get; private set; }

    public async Task<IActionResult> OnGetAsync()
    {
        if (Id is null) return Page();

        var post = await db.Posts.FindAsync(Id);
        if (post is null) return NotFound();

        CurrentPhoto = post.CoverImagePath;
        IsService = post.IsService;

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
        var post = Id is null ? new Post() : await db.Posts.FindAsync(Id);
        if (post is null) return NotFound();
        CurrentPhoto = post.CoverImagePath;
        IsService = post.IsService;

        if (Photo?.Length > PhotoStore.MaxBytes)
            ModelState.AddModelError("Photo", "De foto mag maximaal 25 MB zijn.");

        if (!ModelState.IsValid)
        {
            // The browser forgets the chosen file when the form comes back
            if (Photo is not null)
                ModelState.AddModelError("Photo", "Er is nog niets opgeslagen. Kies de foto opnieuw.");
            return Page();
        }

        string? newPhoto = null;
        if (Photo is not null)
        {
            using var upload = Photo.OpenReadStream();
            newPhoto = photos.Save(upload);
            if (newPhoto is null)
            {
                ModelState.AddModelError("Photo", "Dit bestand kan niet worden gebruikt. Kies een foto in JPG, PNG of WebP van maximaal 64 megapixel.");
                return Page();
            }
        }

        if (Id is null)
        {
            // The URL is made once, so links to a post keep working when its title changes
            post.Slug = await FreeSlugAsync(Input.Title);
            db.Posts.Add(post);
        }

        post.Title = Input.Title;
        post.Summary = Input.Summary;
        post.Tags = Input.Tags;
        post.BodyMarkdown = Input.BodyMarkdown;
        // A service is always visible, whatever the form sends
        post.IsPublished = post.IsService || Input.IsPublished;
        post.UpdatedAt = DateTime.UtcNow;
        if (newPhoto is not null || RemovePhoto) post.CoverImagePath = newPhoto;
        await db.SaveChangesAsync();

        // Only delete the old photo when the post no longer uses it
        if (post.CoverImagePath != CurrentPhoto) photos.Delete(CurrentPhoto);

        TempData["Message"] = $"\"{post.Title}\" is opgeslagen.";
        return RedirectToPage(ListPage);
    }

    // The button "Voorbeeld": shows the text and photo, saves nothing
    public async Task<IActionResult> OnPostPreviewAsync()
    {
        var post = Id is null ? new Post() : await db.Posts.FindAsync(Id);
        if (post is null) return NotFound();
        IsService = post.IsService;

        // Start with the photo the post has now, unless it will be removed
        if (!RemovePhoto) PreviewPhoto = post.CoverImagePath;

        if (Photo?.Length > PhotoStore.MaxBytes)
        {
            ModelState.AddModelError("Photo", "De foto mag maximaal 25 MB zijn.");
        }
        else if (Photo is not null)
        {
            using var upload = Photo.OpenReadStream();
            var newPhoto = photos.MakeSmaller(upload);
            if (newPhoto is null)
                ModelState.AddModelError("Photo", "Dit bestand kan niet worden gebruikt. Kies een foto in JPG, PNG of WebP van maximaal 64 megapixel.");
            else
                PreviewPhoto = "data:image/webp;base64," + Convert.ToBase64String(newPhoto);
        }

        ShowPreview = true;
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