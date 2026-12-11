// ComboClearButton.cs
// Andrew Baylis
// 02 05 2026

#region using

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

#endregion

namespace AJBAvalonia;

public class ComboClearButton : Button
{
    #region Static Fields

    public static readonly StyledProperty<double> ClearPathSizeProperty =
        AvaloniaProperty.Register<ComboClearButton, double>(nameof(ClearPathSize), 10);

    public static readonly StyledProperty<IBrush?> DisabledForegroundProperty =
        AvaloniaProperty.Register<ComboClearButton, IBrush?>(nameof(DisabledForeground));

    public static readonly StyledProperty<IBrush?> PointerOverBackgroundProperty =
        AvaloniaProperty.Register<ComboClearButton, IBrush?>(nameof(PointerOverBackground));

    public static readonly StyledProperty<IBrush?> PressedBackgroundProperty =
        AvaloniaProperty.Register<ComboClearButton, IBrush?>(nameof(PressedBackground));

    #endregion

    #region Public Properties

    public IBrush? DisabledForeground
    {
        get => GetValue(DisabledForegroundProperty);
        set => SetValue(DisabledForegroundProperty, value);
    }

    public IBrush? PointerOverBackground
    {
        get => GetValue(PointerOverBackgroundProperty);
        set => SetValue(PointerOverBackgroundProperty, value);
    }

    public IBrush? PressedBackground
    {
        get => GetValue(PressedBackgroundProperty);
        set => SetValue(PressedBackgroundProperty, value);
    }

    public double ClearPathSize
    {
        get => GetValue(ClearPathSizeProperty);
        set => SetValue(ClearPathSizeProperty, value);
    }

    #endregion
}