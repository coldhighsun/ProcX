using System.Globalization;
using System.Windows.Data;
using ProcX.App.Localization;

namespace ProcX.App.Converters;

/// <summary>
/// Formats a bound value with a localized format string; the converter parameter is the resource key,
/// e.g. <c>StatusProcesses</c> for <c>Processes: {0}</c>.
/// </summary>
[ValueConversion(typeof(object), typeof(string))]
public sealed class LocFormatConverter : IValueConverter
{
    /// <inheritdoc />
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        parameter is string key ? Loc.Format(key, value) : null;

    /// <inheritdoc />
    /// <exception cref="NotSupportedException">Always; the conversion is one-way.</exception>
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
