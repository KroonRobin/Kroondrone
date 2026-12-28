using SkiaSharp;

namespace KroonDrone.Web.Services;

// Saves uploaded photos in one folder, outside wwwroot
public class PhotoStore(IConfiguration config)
{
    public const long MaxBytes = 25 * 1024 * 1024; // 25 MB
    private const int MaxPixels = 64_000_000;      // 64 megapixels, enough for a 48 megapixel drone photo
    private const int MaxSide = 1600;

    public string Folder { get; } =
        Directory.CreateDirectory(Path.GetFullPath(config["Uploads:Folder"]!)).FullName;

    // Returns a smaller copy of the photo, or null when the file is not a photo we accept
    public byte[]? MakeSmaller(Stream upload)
    {
        // Look at the content of the file, not at its name
        using var data = SKData.Create(upload);
        using var codec = SKCodec.Create(data);
        if (codec is null) return null;

        if (codec.EncodedFormat is not (SKEncodedImageFormat.Jpeg or SKEncodedImageFormat.Png or SKEncodedImageFormat.Webp))
            return null;
        if ((long)codec.Info.Width * codec.Info.Height > MaxPixels) return null;

        using var photo = SKImage.FromEncodedData(data);
        if (photo is null) return null;

        // Draw the photo again, smaller. The new file has no hidden data, such as the GPS location
        var scale = Math.Min(1f, (float)MaxSide / Math.Max(photo.Width, photo.Height));
        var size = new SKImageInfo(
            Math.Max(1, (int)(photo.Width * scale)),
            Math.Max(1, (int)(photo.Height * scale)),
            SKColorType.Rgba8888, SKAlphaType.Premul, SKColorSpace.CreateSrgb());

        using var surface = SKSurface.Create(size);
        surface.Canvas.DrawImage(photo, SKRect.Create(size.Width, size.Height),
            new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
        using var small = surface.Snapshot();
        using var webp = small.Encode(SKEncodedImageFormat.Webp, 80);

        return webp.ToArray();
    }

    // Returns the path for the website, or null when the file is not a photo we accept
    public string? Save(Stream upload)
    {
        var photo = MakeSmaller(upload);
        if (photo is null) return null;

        // Our own random name, never the name of the uploaded file
        var name = $"{Guid.NewGuid():N}.webp";
        File.WriteAllBytes(Path.Combine(Folder, name), photo);
        return $"/uploads/{name}";
    }

    // Only deletes uploaded photos, so the images in wwwroot are safe
    public void Delete(string? path)
    {
        if (path is null || !path.StartsWith("/uploads/")) return;
        File.Delete(Path.Combine(Folder, Path.GetFileName(path)));
    }
}
