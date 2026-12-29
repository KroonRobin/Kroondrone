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

        // Read a big photo at a smaller size straight away, that needs much less memory
        var readSize = codec.Info.Size;
        for (var part = 1; part < 8; part++)
        {
            var option = codec.GetScaledDimensions(part / 8f);
            if (Math.Max(option.Width, option.Height) < MaxSide) continue;
            readSize = option;
            break;
        }

        using var pixels = new SKBitmap(new SKImageInfo(readSize.Width, readSize.Height,
            SKColorType.Rgba8888, SKAlphaType.Premul, SKColorSpace.CreateSrgb()));
        var result = codec.GetPixels(pixels.Info, pixels.GetPixels());
        if (result is not (SKCodecResult.Success or SKCodecResult.IncompleteInput)) return null;
        pixels.SetImmutable();
        using var photo = SKImage.FromBitmap(pixels);

        // A phone often saves a photo on its side, with a note how to turn it
        var turn = codec.EncodedOrigin switch
        {
            SKEncodedOrigin.RightTop => 90,
            SKEncodedOrigin.BottomRight => 180,
            SKEncodedOrigin.LeftBottom => 270,
            _ => 0
        };
        var onItsSide = turn is 90 or 270;

        // Draw the photo again, smaller. The new file has no hidden data, such as the GPS location
        var scale = Math.Min(1f, (float)MaxSide / Math.Max(photo.Width, photo.Height));
        var width = Math.Max(1, (int)(photo.Width * scale));
        var height = Math.Max(1, (int)(photo.Height * scale));
        var size = new SKImageInfo(onItsSide ? height : width, onItsSide ? width : height,
            SKColorType.Rgba8888, SKAlphaType.Premul, SKColorSpace.CreateSrgb());

        using var surface = SKSurface.Create(size);
        surface.Canvas.Translate(size.Width / 2f, size.Height / 2f);
        surface.Canvas.RotateDegrees(turn);
        surface.Canvas.DrawImage(photo, SKRect.Create(-width / 2f, -height / 2f, width, height),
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
