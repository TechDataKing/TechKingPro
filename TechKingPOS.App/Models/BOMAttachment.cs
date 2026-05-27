using System.IO;
using System.Windows.Media.Imaging;

namespace TechKingPOS.App.Models
{
    public class BOMAttachment
    {
        public int Id { get; set; }

        public int BOMId { get; set; }

        public string FileName { get; set; } = "";

        public string FileType { get; set; } = "";

        public byte[] FileData { get; set; } = Array.Empty<byte>();

        public BitmapImage? PreviewImage
        {
            get
            {
                try
                {
                    if (FileData == null || FileData.Length == 0)
                        return null;

                    var ext = FileType.ToLower();

                    if (ext == ".png" ||
                        ext == ".jpg" ||
                        ext == ".jpeg")
                    {
                        using var ms = new MemoryStream(FileData);

                        var image = new BitmapImage();

                        image.BeginInit();
                        image.CacheOption = BitmapCacheOption.OnLoad;
                        image.StreamSource = ms;
                        image.EndInit();
                        image.Freeze();

                        return image;
                    }

                    return new BitmapImage(
                        new Uri("pack://application:,,,/Assets/file.png"));
                }
                catch
                {
                    return null;
                }
            }
        }
    }
}