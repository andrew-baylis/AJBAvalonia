// DynamicBrushBindingExtension.cs
// Andrew Baylis
// 02 05 2026

#region using

using Avalonia;
using Avalonia.Data;
using Avalonia.Media;
using Avalonia.Media.Immutable;

#endregion

namespace AJBAvalonia;

/// <summary>
///     Use in XAML as {ab:DynamicBrush Color=colorValue, LuminancePercent = value, SaturationPercent = value, HuePercent =
///     value}
///     If the colorValue is a {DynamicResource..} then when this changes or if the values change, the color is updated.
///     We could also use the Brush property to set a solidcolorbrush value
/// </summary>
public class DynamicBrushBindingExtension : AvaloniaObject
{
    #region Static Fields

    public static readonly StyledProperty<IBrush?> BrushProperty =
        AvaloniaProperty.Register<DynamicBrushBindingExtension, IBrush?>(nameof(Brush));

    public static readonly StyledProperty<Color?> ColorProperty =
        AvaloniaProperty.Register<DynamicBrushBindingExtension, Color?>(nameof(Color));

    public static readonly StyledProperty<double> HuePercentProperty =
        AvaloniaProperty.Register<DynamicBrushBindingExtension, double>(nameof(HuePercent), 100d);

    public static readonly StyledProperty<double> LuminancePercentProperty =
        AvaloniaProperty.Register<DynamicBrushBindingExtension, double>(nameof(LuminancePercent), 100d);

    public static readonly DirectProperty<DynamicBrushExtension, IBrush> ModifiedBrushProperty =
        AvaloniaProperty.RegisterDirect<DynamicBrushExtension, IBrush>(nameof(ModifiedBrush), o => o.ModifiedBrush);

    public static readonly StyledProperty<double> SaturationPercentProperty =
        AvaloniaProperty.Register<DynamicBrushBindingExtension, double>(nameof(SaturationPercent), 100d);

    #endregion

    #region Private fields

    private IBrush _modifiedBrush = new SolidColorBrush(Colors.Yellow);

    #endregion

    #region Public Properties

    public Color? Color
    {
        get => GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    public IBrush ModifiedBrush
    {
        get => _modifiedBrush;
        private set => SetAndRaise(ModifiedBrushProperty, ref _modifiedBrush, value);
    }

    public IBrush? Brush
    {
        get => GetValue(BrushProperty);
        set => SetValue(BrushProperty, value);
    }

    /// <summary>
    ///     Changes the hue value by the percentage. If negative, it adjusts the gap between the hue value and 360
    /// </summary>
    public double HuePercent
    {
        get => GetValue(HuePercentProperty);
        set => SetValue(HuePercentProperty, value);
    }

    /// <summary>
    ///     Changes the luminance value by the percentage. If negative, it adjusts the gap between the luminance and 1.0
    /// </summary>
    public double LuminancePercent
    {
        get => GetValue(LuminancePercentProperty);
        set => SetValue(LuminancePercentProperty, value);
    }

    /// <summary>
    ///     Changes the saturation by the percentage. If negative, it adjusts the gap between the saturation and 1.0
    /// </summary>
    public double SaturationPercent
    {
        get => GetValue(SaturationPercentProperty);
        set => SetValue(SaturationPercentProperty, value);
    }

    #endregion

    #region Public methods

    public BindingBase ProvideValue(IServiceProvider serviceProvider)
    {
        //return this.ToBinding();
        return new ReflectionBinding(nameof(ModifiedBrush)) { Source = this };
    }

    #endregion

    #region Protected methods

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == BrushProperty)
        {
            if (change.NewValue is ISolidColorBrush s)
            {
                Color = s.Color;
            }
        }
        else if (change.Property == ColorProperty || change.Property == HuePercentProperty ||
                 change.Property == LuminancePercentProperty || change.Property == SaturationPercentProperty)
        {
            DoUpdateColor();
        }
    }

    #endregion

    #region Private methods

    private void DoUpdateColor()
    {
        if (Color is { A: > 0 })
        {
            var c = MakeNewColor(Color.Value);
            ModifiedBrush = new ImmutableSolidColorBrush(c);
        }
    }

    private Color MakeNewColor(Color SourceColor)
    {
        var hsl = SourceColor.ToHsl();
        var saturation = hsl.S;
        var luminance = hsl.L;
        var hue = hsl.H;
        if (SaturationPercent < 0)
        {
            saturation -= (1 - saturation) * SaturationPercent / 100d; //- as saturationpercent is negative
        }
        else
        {
            saturation *= SaturationPercent / 100d;
        }

        if (HuePercent < 0)
        {
            hue -= (360 - hue) * HuePercent / 100d;
        }
        else
        {
            hue *= HuePercent / 100d;
        }

        if (LuminancePercent < 0)
        {
            luminance -= (1 - luminance) * LuminancePercent / 100d;
        }
        else
        {
            luminance *= LuminancePercent / 100d;
        }

        var lighHSL = HslColor.FromHsl(Math.Clamp(hue, 0, 360d), Math.Clamp(saturation, 0d, 1d),
            Math.Clamp(luminance, 0, 1d));
        return lighHSL.ToRgb();
    }

    #endregion
}