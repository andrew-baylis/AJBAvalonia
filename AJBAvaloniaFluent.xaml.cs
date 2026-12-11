// AJBAvaloniaFluent.xaml.cs
// Andrew Baylis
// 02 05 2026

#region using

using Avalonia.Markup.Xaml;
using Avalonia.Styling;

#endregion

namespace AJBAvalonia;

public class AJBControlsFluent : Styles
{
    public AJBControlsFluent(IServiceProvider? sp = null)
    {
        AvaloniaXamlLoader.Load(sp, this);
    }
}