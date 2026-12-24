using System;
using System.Windows.Media.Imaging;
namespace PluginPractice.Services
{
    public static class IconLoadService
    {
        public static BitmapSource Load(string fileName, int pixelSize)
        {
            string assemblyName = typeof(IconLoadService).Assembly.GetName().Name;
            string uri = $"pack://application:,,,/{assemblyName};component/Images/{fileName}";

            BitmapImage image = new BitmapImage();
            image.BeginInit();
            image.UriSource = new Uri(uri, UriKind.Absolute);
            image.DecodePixelWidth = pixelSize;
            image.DecodePixelHeight = pixelSize;
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();

            int stride = (image.PixelWidth * image.Format.BitsPerPixel + 7) / 8;
            byte[] pixels = new byte[stride * image.PixelHeight];
            image.CopyPixels(pixels, stride, 0);

            BitmapSource normalized = BitmapSource.Create(
                image.PixelWidth,
                image.PixelHeight,
                96,
                96,
                image.Format,
                null,
                pixels,
                stride);
            normalized.Freeze();
            return normalized;
        }
    }
}