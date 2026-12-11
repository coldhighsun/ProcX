using System.Globalization;
using System.Windows.Data;
using ProcX.App.Localization;

namespace ProcX.App.Converters;

/// <summary>
/// Shows an enum value with its localized name, looked up as <c>{EnumTypeName}_{Value}</c> in the string resources.
/// </summary>
[ValueConversion(typeof(Enum), typeof(string))]
public sealed class EnumNameConverter : IValueConverter
{
    /// <inheritdoc />
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is Enum e ? Loc.EnumName(e) : null;

    /// <inheritdoc />
    /// <exception cref="NotSupportedException">Always; the conversion is one-way.</exception>
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
