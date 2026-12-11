// ColorLightnessExtension.cs
// Andrew Baylis
// 02 05 2026

using Avalonia;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace AJBAvalonia;

public class ColorLightnessExtension : MarkupExtension
{
    #region Public Properties

    public Color SourceColor { get; set; }

    public double Ratio { get; set; } = 1.25;

    #endregion

    #region Public methods

    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        var hsl = SourceColor.ToHsl();
        var lightness = hsl.L * Ratio;
        var lighHSL = HslColor.FromHsl(hsl.H, hsl.S, Math.Clamp(lightness, 0, 1));
        var lightColor = lighHSL.ToRgb();

        var provideValueTarget = (IProvideValueTarget?)serviceProvider.GetService(typeof(IProvideValueTarget));
        var propertyType = (provideValueTarget?.TargetProperty as AvaloniaProperty)?.PropertyType;
        if (propertyType == typeof(IBrush))
        {
            return new ImmutableSolidColorBrush(lightColor);
        }

        return lightColor;
    }

    #endregion
}