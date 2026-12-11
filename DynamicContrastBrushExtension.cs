// DynamicContrastBrushExtension.cs
// Andrew Baylis
// 02 05 2026

#region using

using Avalonia;
using Avalonia.Data;
using Avalonia.Media;

#endregion

namespace AJBAvalonia;

/// <summary>
///     Use in XAML as {ab:DynamicContrastBrush Brush= value}
///     If the brushValue is a {DynamicResource..} then when this changes or if the values change, the color is updated.
/// </summary>
public class DynamicContrastBrushExtension : AvaloniaObject
{
    #region Static Fields

    public static readonly StyledProperty<IBrush?> BrushProperty =
        AvaloniaProperty.Register<DynamicContrastBrushExtension, IBrush?>(nameof(Brush));

    public static readonly DirectProperty<DynamicContrastBrushExtension, IBrush?> ModifiedBrushProperty =
        AvaloniaProperty.RegisterDirect<DynamicContrastBrushExtension, IBrush?>(nameof(ModifiedBrush),
            o => o.ModifiedBrush);

    #endregion

    #region Private fields

    private IBrush? _modifiedBrush = new SolidColorBrush(Colors.Black);

    #endregion

    #region Public Properties

    public IBrush? Brush
    {
        get => GetValue(BrushProperty);
        set => SetValue(BrushProperty, value);
    }

    public IBrush? ModifiedBrush
    {
        get => _modifiedBrush;
        private set => SetAndRaise(ModifiedBrushProperty, ref _modifiedBrush, value);
    }

    #endregion

    #region Public methods

    public object ProvideValue(IServiceProvider serviceProvider)
    {
        return new Binding(nameof(ModifiedBrush)) { Source = this };
    }

    #endregion

    #region Protected methods

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == BrushProperty)
        {
            UpdateModifiedBrush();
        }
    }

    #endregion

    #region Private methods

    private void UpdateModifiedBrush()
    {
        if (Brush is ISolidColorBrush solidColorBrush)
        {
            ModifiedBrush = solidColorBrush.GetTextContrastBrush();
        }
    }

    #endregion
}