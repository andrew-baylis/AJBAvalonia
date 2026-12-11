// WeakEventExtensions.cs
// Andrew Baylis
// 02 05 2026

#region using

using System.ComponentModel;
using Avalonia.Utilities;

#endregion

namespace AJBAvalonia;

public static class WeakEventExtensions
{
    #region Public methods

    public static void PropertyChangedSubscribe<THostClass>(INotifyPropertyChanged target,
        EventHandler<PropertyChangedEventArgs> handlerInHost) where THostClass : class
    {
        WeakEventHandlerManager.Subscribe<INotifyPropertyChanged, PropertyChangedEventArgs, THostClass>(target,
            nameof(INotifyPropertyChanged.PropertyChanged), handlerInHost);
    }

    public static void PropertyChangedUnsubscribe<THostClass>(INotifyPropertyChanged target,
        EventHandler<PropertyChangedEventArgs> handlerInHost) where THostClass : class
    {
        WeakEventHandlerManager.Unsubscribe<PropertyChangedEventArgs, THostClass>(target,
            nameof(INotifyPropertyChanged.PropertyChanged), handlerInHost);
    }

    #endregion
}