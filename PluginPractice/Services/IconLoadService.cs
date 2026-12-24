using System;
using System.Windows.Media.Imaging;
namespace PluginPractice.Services
{
    public static class IconLoadService
    {
        public static BitmapImage Load(string fileName, int pixelSize)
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
            image.Freeze();
            return image;
        }
    }
}