using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace PluginPractice.Services
{
    public static class IconLoadService
    {
        public static BitmapImage Load(string fileName)
        {
            string assemblyName = typeof(IconLoadService).Assembly.GetName().Name;
            string uri = $"pack://application:,,,/{assemblyName};component/Images/{fileName}";
            return new BitmapImage(new Uri(uri, UriKind.Absolute));
        }
    }
}
