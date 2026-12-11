// DragArgs.cs
// Andrew Baylis
// 14 07 2026

#region using

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

#endregion

namespace AJBAvalonia.DragDropInternal;

internal class DragArgs : RoutedEventArgs
{
    public DragArgs(object? sourceData, Control? sourceItem, IDataTransfer data, PointerPressedEventArgs pointerArgs)
    {
        PointerArgs = pointerArgs;
        SourceData = sourceData;
        SourceItem = sourceItem;
        Data = data;
    }

    #region Public Properties

    public Control? SourceItem { get; }

    public IDataTransfer Data { get; }

    public PointerPressedEventArgs PointerArgs { get; }

    public object? SourceData { get; }

    #endregion

    #region Public methods

    public Point GetPosition(Visual? relativeTo)
    {
        return PointerArgs.GetPosition(relativeTo);
    }

    #endregion
}