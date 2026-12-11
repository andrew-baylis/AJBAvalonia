// AJBAvaloniaSimple.xaml.cs
// Andrew Baylis
// 02 05 2026

#region using

using Avalonia.Markup.Xaml;
using Avalonia.Styling;

#endregion

namespace AJBAvalonia;

public class AJBControlsSimple : Styles
{
    public AJBControlsSimple(IServiceProvider? sp = null)
    {
        AvaloniaXamlLoader.Load(sp, this);
    }
}