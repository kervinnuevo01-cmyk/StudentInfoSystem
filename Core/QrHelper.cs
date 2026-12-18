using System.Drawing.Imaging;
using QRCoder;

namespace StudentInfoSystem;

public static class QrHelper
{
    public static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "QRCodes", "Students");

    public static Bitmap Create(string text)
    {
        using var generator = new QRCodeGenerator();
        var data = generator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
        byte[] png = new PngByteQRCode(data).GetGraphic(10);
        using var ms = new MemoryStream(png);
        using var source = new Bitmap(ms);
        return new Bitmap(source);
    }

    public static void Save(string studentNumber)
    {
        Directory.CreateDirectory(Folder);
        using var qr = Create(studentNumber);
        qr.Save(PathFor(studentNumber), ImageFormat.Png);
    }

    public static void Delete(string studentNumber)
    {
        string path = PathFor(studentNumber);
        if (File.Exists(path)) File.Delete(path);
    }

    private static string PathFor(string studentNumber) => Path.Combine(Folder, studentNumber + ".png");
}
