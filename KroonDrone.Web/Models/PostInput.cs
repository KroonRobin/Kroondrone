using System.ComponentModel.DataAnnotations;

namespace KroonDrone.Web.Models;

// Only the fields that someone may fill in on the form
public class PostInput
{
    [Display(Name = "Titel")]
    [Required(ErrorMessage = "Vul een titel in.")]
    [StringLength(100, ErrorMessage = "De titel mag maximaal 100 tekens zijn.")]
    public string Title { get; set; } = "";

    [Display(Name = "Samenvatting (niet verplicht)")]
    [StringLength(300, ErrorMessage = "De samenvatting mag maximaal 300 tekens zijn.")]
    public string? Summary { get; set; }

    [Display(Name = "Labels, met komma's ertussen (niet verplicht)")]
    [StringLength(100, ErrorMessage = "De labels mogen samen maximaal 100 tekens zijn.")]
    public string? Tags { get; set; }

    [Display(Name = "Tekst")]
    [Required(ErrorMessage = "Vul een tekst in.")]
    public string BodyMarkdown { get; set; } = "";

    public bool IsPublished { get; set; }
}