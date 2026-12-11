// WindowIconToImageSourceConverter.cs
// Andrew Baylis
// 02 05 2026

using System.Globalization;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Media;
using Avalonia.Media.Imaging;

namespace AJBAvalonia.Converters;

public class WindowIconToImageSourceConverter : IValueConverter
{
    #region IValueConverter interface

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is WindowIcon windowIcon && targetType.IsAssignableFrom(typeof(IImage)))
        {
            using var stream = new MemoryStream();
            windowIcon.Save(stream);
            stream.Position = 0;
            return new Bitmap(stream);
        }

        if (value is IImage image)
        {
            return image;
        }

        return null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }

    #endregion
}