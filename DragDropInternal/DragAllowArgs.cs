// DragAllowArgs.cs
// Andrew Baylis
// 14 07 2026

#region using

using Avalonia.Input;

#endregion

namespace AJBAvalonia.DragDropInternal;

internal class DragAllowArgs : EventArgs
{
    public DragAllowArgs(PointerPressedEventArgs pointerArgs)
    {
        PointerArgs = pointerArgs;
        Allow = true;
    }

    #region Public Properties

    public PointerPressedEventArgs PointerArgs { get; }

    public bool Allow { get; set; }

    #endregion
}