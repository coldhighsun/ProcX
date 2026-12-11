using System.Globalization;
using System.Resources;

namespace ProcX.App.Localization;

/// <summary>
/// Looks up localized UI strings from the embedded <c>Strings</c> resources in the current UI culture.
/// </summary>
public static class Loc
{
    /// <summary>
    /// The resource manager over <c>Resources/Strings*.resx</c>; falls back to the English neutral resources.
    /// </summary>
    private static readonly ResourceManager Manager = new("ProcX.App.Resources.Strings", typeof(Loc).Assembly);

    /// <summary>
    /// Gets a localized string.
    /// </summary>
    /// <param name="key">The resource key.</param>
    /// <returns>The string, or <paramref name="key"/> itself if no resource has that key.</returns>
    public static string Get(string key) => Manager.GetString(key, CultureInfo.CurrentUICulture) ?? key;

    /// <summary>
    /// Gets a localized string and substitutes its placeholders.
    /// </summary>
    /// <param name="key">The resource key.</param>
    /// <param name="args">The values for <c>{0}</c>, <c>{1}</c>, and so on.</param>
    /// <returns>The formatted string.</returns>
    public static string Format(string key, params object?[] args) =>
        string.Format(CultureInfo.CurrentCulture, Get(key), args);

    /// <summary>
    /// Gets the display name of an enum value from the resource <c>{EnumTypeName}_{Value}</c>.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The localized name, or the plain value name if no resource exists.</returns>
    public static string EnumName(Enum value) =>
        Manager.GetString($"{value.GetType().Name}_{value}", CultureInfo.CurrentUICulture) ?? value.ToString();

    /// <summary>
    /// Gets the keys defined by the neutral (English) resources, for completeness checks.
    /// </summary>
    /// <returns>The keys.</returns>
    internal static IReadOnlyCollection<string> NeutralKeys() => KeysOf(CultureInfo.InvariantCulture);

    /// <summary>
    /// Gets the keys a culture's resources define themselves, without those inherited from a parent culture.
    /// </summary>
    /// <param name="culture">The culture; <see cref="CultureInfo.InvariantCulture"/> selects the English resources.</param>
    /// <returns>The keys.</returns>
    internal static IReadOnlyCollection<string> KeysOf(CultureInfo culture)
    {
        var set = Manager.GetResourceSet(culture, createIfNotExists: true, tryParents: false);
        return set is null ? [] : [.. set.Cast<System.Collections.DictionaryEntry>().Select(static e => (string)e.Key)];
    }

    /// <summary>
    /// Gets a string exactly as defined for a culture, without falling back to a parent culture.
    /// </summary>
    /// <param name="key">The resource key.</param>
    /// <param name="culture">The culture.</param>
    /// <returns>The string, or <see langword="null"/> if the culture's resources do not define it.</returns>
    internal static string? GetExact(string key, CultureInfo culture)
    {
        var set = Manager.GetResourceSet(culture, createIfNotExists: true, tryParents: false);
        return set?.GetString(key);
    }
}
