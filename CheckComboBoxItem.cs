// CheckComboBoxItem.cs
// Andrew Baylis
// 02 05 2026

#region using

using Avalonia;
using Avalonia.Data;

#endregion

namespace AJBAvalonia;

/// <summary>
///     Represents an item in the check combo box, wrapping the original item data and selection state.
/// </summary>
public class CheckComboBoxItem(object? itemData) : AvaloniaObject
{
    #region Static Fields

    public static readonly StyledProperty<bool> IsSelectedProperty =
        AvaloniaProperty.Register<CheckComboBoxItem, bool>(nameof(IsSelected), defaultBindingMode: BindingMode.TwoWay);

    #endregion

    #region Public Properties

    /// <summary>
    ///     Gets or sets a value indicating whether the item is selected.
    /// </summary>
    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    /// <summary>
    ///     Gets the wrapped item data for this check item.
    /// </summary>
    public object? ItemData { get; } = itemData;

    #endregion
}