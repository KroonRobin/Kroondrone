using Ganss.Xss;
using KroonDrone.Web.Models;
using Markdig;
using Microsoft.AspNetCore.Html;

namespace KroonDrone.Web.Services;

// Turns the Markdown of a post into safe HTML
public class PostText
{
    // DisableHtml: HTML typed in a post is shown as plain text
    private readonly MarkdownPipeline _pipeline = new MarkdownPipelineBuilder().DisableHtml().Build();

    // Second lock on the door: removes scripts and unsafe links from the result
    private readonly HtmlSanitizer _sanitizer = new();

    public IHtmlContent ToHtml(string markdown) =>
        new HtmlString(_sanitizer.Sanitize(Markdown.ToHtml(markdown, _pipeline)));

    // The summary, or the first part of the post when there is no summary
    public string Excerpt(Post post, int maxLength = 160)
    {
        if (!string.IsNullOrWhiteSpace(post.Summary)) return post.Summary;

        var words = Markdown.ToPlainText(post.BodyMarkdown, _pipeline)
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var text = string.Join(' ', words);
        if (text.Length <= maxLength) return text;

        // Cut at the last space, so no word is cut in half
        var end = text.LastIndexOf(' ', maxLength);
        return text[..(end > 0 ? end : maxLength)] + "...";
    }
}
