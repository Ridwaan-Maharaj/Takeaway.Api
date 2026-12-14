using SkiaSharp;
using System.Security.Cryptography;

namespace Takeaway.Api.Services;

public class ImageStorageService(IConfiguration cfg)
{
    public async Task<string> SaveAsync(string itemName, IFormFile file, CancellationToken ct)
    {
        if (file.Length == 0 || file.Length > cfg.GetValue<long>("Storage:MaxUploadBytes"))
            throw new InvalidOperationException("File is empty or too large.");

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var allowed = cfg.GetSection("Storage:AllowedExtensions").Get<string[]>() ?? [];
        if (!allowed.Contains(ext))
            throw new InvalidOperationException("Unsupported file type.");

        // 1. Validate & Resize using SkiaSharp
        using var inputStream = file.OpenReadStream();
        using var originalBitmap = SKBitmap.Decode(inputStream);

        if (originalBitmap == null)
            throw new InvalidOperationException("Not a valid image.");

        // Calculate new dimensions to fit within 800x800
        var (newWidth, newHeight) = CalculateDimensions(originalBitmap.Width, originalBitmap.Height, 800, 800);

        using var resizedBitmap = originalBitmap.Resize(new SKImageInfo(newWidth, newHeight), new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear)); if (resizedBitmap == null)
            throw new InvalidOperationException("Failed to resize image.");

        // 2. Save as JPEG with 82% quality
        using var image = SKImage.FromBitmap(resizedBitmap);
        using var data = image.Encode(SKEncodedImageFormat.Jpeg, 82);

        // 3. Generate content hash for the filename
        var bytes = data.ToArray();
        var hash = Convert.ToHexString(SHA256.HashData(bytes))[..8].ToLowerInvariant();
        var safeName = $"{Slug(itemName)}-{hash}.jpg";

        var folder = Path.GetFullPath(cfg["Storage:MenuImagesPath"]!);
        Directory.CreateDirectory(folder);
        await File.WriteAllBytesAsync(Path.Combine(folder, safeName), bytes, ct);

        return $"menu/{safeName}";
    }

    // Helper to maintain aspect ratio
    private (int width, int height) CalculateDimensions(int originalWidth, int originalHeight, int maxWidth, int maxHeight)
    {
        var ratioX = (double)maxWidth / originalWidth;
        var ratioY = (double)maxHeight / originalHeight;
        var ratio = Math.Min(ratioX, ratioY);

        var newWidth = (int)(originalWidth * ratio);
        var newHeight = (int)(originalHeight * ratio);

        // Ensure we don't scale up images that are already smaller
        if (newWidth <= maxWidth && newHeight <= maxHeight && originalWidth <= maxWidth && originalHeight <= maxHeight)
        {
            return (originalWidth, originalHeight);
        }

        return (newWidth, newHeight);
    }

    public void Delete(string? imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath)) return;
        var folder = Path.GetFullPath(cfg["Storage:MenuImagesPath"]!);
        var path = Path.Combine(folder, Path.GetFileName(imagePath));
        if (File.Exists(path)) File.Delete(path);
    }

    private static string Slug(string s) =>
        string.Concat(s.ToLowerInvariant()
            .Select(c => char.IsLetterOrDigit(c) ? c : '-'))
            .Trim('-');
}