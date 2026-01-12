using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media.Imaging;

namespace ImageViewer.Converters
{
    public class ImageBitmapSourceConverter : MarkupExtension, IValueConverter
    {
        /// <summary>
        /// Whether to set DecodePixelWidth or DecodePixelHeight for downsampling
        /// </summary>
        public bool SetDecodePixel { get; set; } = false;

        /// <summary>
        /// Downsampling DecodePixelWidth
        /// </summary>
        public double DecodeWidth { get; set; } = 0;

        /// <summary>
        /// Downsampling DecodePixelHeight
        /// </summary>
        public double DecodeHeight { get; set; } = 0;


        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is null)
            {
                return value;
            }

            var path = value.ToString();
            if (!File.Exists(path))
            {
                return null;
            }

            var bitmapImage = new BitmapImage();
            var stream = File.OpenRead(path);
            bitmapImage.BeginInit();
            bitmapImage.StreamSource = stream;
            bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
            if (SetDecodePixel)
            {
                if (DecodeWidth == 0)
                {
                    bitmapImage.DecodePixelHeight = (int)DecodeHeight;
                }
                else
                {
                    bitmapImage.DecodePixelWidth = (int)DecodeWidth;
                }
            }
            bitmapImage.EndInit();
            bitmapImage.Freeze();
            stream.Close();
            stream.Dispose();

            return bitmapImage;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value;
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return this;
        }
    }
}
