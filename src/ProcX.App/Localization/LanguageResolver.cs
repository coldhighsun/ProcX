using System.Globalization;
using ProcX.Application.Settings;

namespace ProcX.App.Localization;

/// <summary>
/// Maps the language setting to the UI culture the application should run in.
/// </summary>
public static class LanguageResolver
{
    /// <summary>
    /// Gets the UI culture for a language setting.
    /// </summary>
    /// <param name="language">The setting.</param>
    /// <returns>The culture, or <see langword="null"/> to keep the culture Windows provides.</returns>
    public static CultureInfo? Resolve(AppLanguage language) => language switch
    {
        AppLanguage.English => CultureInfo.GetCultureInfo("en"),
        AppLanguage.SimplifiedChinese => CultureInfo.GetCultureInfo("zh-Hans"),
        AppLanguage.TraditionalChinese => CultureInfo.GetCultureInfo("zh-Hant"),
        _ => null,
    };
}
