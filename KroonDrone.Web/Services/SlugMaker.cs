using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace KroonDrone.Web.Services;

// Turns a title into the last part of a URL: "Één dag filmen!" becomes "een-dag-filmen"
public static class SlugMaker
{
    public static string FromTitle(string title)
    {
        // Split é into e and a loose accent, then leave out the accents
        var letters = title.ToLowerInvariant()
            .Normalize(NormalizationForm.FormD)
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark);

        // Everything that is not a letter or a number becomes one dash
        var slug = Regex.Replace(string.Concat(letters), "[^a-z0-9]+", "-").Trim('-');

        return slug == "" ? "bericht" : slug;
    }
}