// BindingExtensions.cs
// Andrew Baylis
// 02 05 2026

#region using

using System.Reflection;
using Avalonia;
using Avalonia.Data;

#endregion

namespace AJBAvalonia;

public static class BindingExtensions
{
    #region Public methods

    public static Type? GetSourceTypeForBinding(this AvaloniaObject element, AvaloniaProperty property)
    {
        var b = BindingOperations.GetBindingExpressionBase(element, property);
        if (b != null)
        {
            var sourcetypeProp = b.GetType().GetProperty("SourceType",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (sourcetypeProp != null)
            {
                return sourcetypeProp.GetValue(b) as Type;
            }
        }

        return null;
    }

    public static object? GetTargetObjectForBinding(this AvaloniaObject element, AvaloniaProperty property)
    {
        var b = BindingOperations.GetBindingExpressionBase(element, property);
        if (b != null)
        {
            var targetObjectMethodInfo = b.GetType().GetMethod("TryGetTarget",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null,
                [typeof(object).MakeByRefType()], null);
            if (targetObjectMethodInfo != null)
            {
                var p = new object?[] { null };
                var result = targetObjectMethodInfo.Invoke(b, p);
                if (result is bool bResult && bResult)
                {
                    return p[0];
                }
            }
        }

        return null;
    }

    #endregion
}