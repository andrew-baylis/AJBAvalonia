// TransparentButton.cs
// Andrew Baylis
// 02 05 2026

using Avalonia.Controls;
using Avalonia.Media;

namespace AJBAvalonia;

internal class TransparentButton : Button
{
    public TransparentButton()
    {
        Background = new SolidColorBrush(Colors.Transparent);
        BorderBrush = new SolidColorBrush(Colors.Transparent);
    }
}