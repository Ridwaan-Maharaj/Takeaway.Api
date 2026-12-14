using QRCoder;
using SkiaSharp;
using System.Text;

namespace Takeaway.Api.Services;

public class EscPosBuilder
{
    private readonly List<byte> _buf = new();
    public int CharsPerLine { get; }

    public EscPosBuilder(int paperWidthMm)
    {
        CharsPerLine = paperWidthMm >= 80 ? 48 : 32;
        Init();
    }

    public byte[] Build() => _buf.ToArray();

    public EscPosBuilder Init()
    {
        _buf.AddRange(new byte[] { 0x1B, 0x40 }); // ESC @
        return this;
    }

    public EscPosBuilder AlignCenter() { _buf.AddRange(new byte[] { 0x1B, 0x61, 0x01 }); return this; }
    public EscPosBuilder AlignLeft() { _buf.AddRange(new byte[] { 0x1B, 0x61, 0x00 }); return this; }

    public EscPosBuilder Size(int width = 0, int height = 0)
    {
        var n = (byte)((width << 4) | height);
        _buf.AddRange(new byte[] { 0x1D, 0x21, n });
        return this;
    }

    public EscPosBuilder Bold(bool on = true) { _buf.AddRange(new byte[] { 0x1B, 0x45, (byte)(on ? 1 : 0) }); return this; }

    public EscPosBuilder Text(string s) { _buf.AddRange(Encoding.UTF8.GetBytes(s)); return this; }
    public EscPosBuilder Line(string s = "") => Text(s).Feed();
    public EscPosBuilder Rule(char c = '-') => Line(new string(c, CharsPerLine));

    public EscPosBuilder Feed(int lines = 1)
    {
        for (int i = 0; i < lines; i++) _buf.Add(0x0A);
        return this;
    }

    public EscPosBuilder Cut() { _buf.AddRange(new byte[] { 0x1D, 0x56, 0x00 }); return this; }
    public EscPosBuilder OpenDrawer() { _buf.AddRange(new byte[] { 0x1B, 0x70, 0x00, 0x19, 0xFA }); return this; }

    public EscPosBuilder QrCode(string data, int moduleSize = 6)
    {
        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.M);
        using var qrCode = new PngByteQRCode(qrCodeData);
        byte[] pngBytes = qrCode.GetGraphic(moduleSize);

        using var originalBitmap = SKBitmap.Decode(pngBytes);
        if (originalBitmap == null) return this;

        int paperWidth = 384;
        int width = originalBitmap.Width;
        int height = originalBitmap.Height;
        if (width > paperWidth) width = paperWidth;

        using var canvasBitmap = new SKBitmap(paperWidth, height);
        using var canvas = new SKCanvas(canvasBitmap);
        canvas.Clear(SKColors.White);

        int startX = (paperWidth - width) / 2;
        using var image = SKImage.FromBitmap(originalBitmap);
        canvas.DrawImage(image, startX, 0);

        int bytesPerLine = paperWidth / 8;
        byte[] imageBytes = new byte[bytesPerLine * height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < paperWidth; x++)
            {
                var pixel = canvasBitmap.GetPixel(x, y);
                if (pixel.Red < 128 && pixel.Green < 128 && pixel.Blue < 128)
                {
                    imageBytes[y * bytesPerLine + (x / 8)] |= (byte)(1 << (7 - (x % 8)));
                }
            }
        }

        _buf.AddRange(new byte[] { 0x1D, 0x76, 0x30, 0x00 });
        _buf.AddRange(new byte[] { (byte)(bytesPerLine & 0xFF), (byte)((bytesPerLine >> 8) & 0xFF) });
        _buf.AddRange(new byte[] { (byte)(height & 0xFF), (byte)((height >> 8) & 0xFF) });
        _buf.AddRange(imageBytes);

        return this;
    }

    public EscPosBuilder TwoColumn(string left, string right)
    {
        if (left.Length + right.Length >= CharsPerLine)
            left = left[..Math.Max(0, CharsPerLine - right.Length - 1)];
        var pad = CharsPerLine - left.Length - right.Length;
        return Line(left + new string(' ', pad) + right);
    }
}