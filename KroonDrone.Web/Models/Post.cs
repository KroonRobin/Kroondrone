using System.ComponentModel.DataAnnotations;

namespace KroonDrone.Web.Models;

// One post = one row in the Posts table
public class Post
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = "";

    // The part of the URL after /projecten/, for example "controle-isolatie-huurwoningen"
    [Required, StringLength(120)]
    public string Slug { get; set; } = "";

    // Short text on the overview. Empty = the first part of the post itself is used
    [StringLength(300)]
    public string? Summary { get; set; }

    [Required]
    public string BodyMarkdown { get; set; } = "";

    // Separated by commas, for example "Thermografie, Huurwoningen". The first one is shown in gold
    [StringLength(100)]
    public string? Tags { get; set; }

    // For example "/images/thermal-img.webp"
    [StringLength(260)]
    public string? CoverImagePath { get; set; }

    // true = a service on /services, false = a project on /projecten
    public bool IsService { get; set; }

    // false = draft, not visible on the site
    public bool IsPublished { get; set; }

    // Always stored in UTC
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Not a column, because it has no setter
    public string[] TagList => (Tags ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
