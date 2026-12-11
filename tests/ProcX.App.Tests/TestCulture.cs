using System.Globalization;
using System.Runtime.CompilerServices;

namespace ProcX.App.Tests;

/// <summary>
/// Pins the UI language to English so assertions on message text do not depend on the machine's Windows language.
/// </summary>
internal static class TestCulture
{
    /// <summary>
    /// Sets the English UI culture before any test runs.
    /// </summary>
    [ModuleInitializer]
    internal static void Initialize()
    {
        var culture = CultureInfo.GetCultureInfo("en");
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        CultureInfo.CurrentUICulture = culture;
    }
}
