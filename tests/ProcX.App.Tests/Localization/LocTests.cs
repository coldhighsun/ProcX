using System.Globalization;
using System.Text.RegularExpressions;
using ProcX.App.Localization;
using ProcX.Application.Settings;
using ProcX.Domain.Processes;

namespace ProcX.App.Tests.Localization;

public partial class LocTests
{
    public static TheoryData<string> Cultures => ["zh-Hans", "zh-Hant"];

    [GeneratedRegex(@"\{(\d+)[^}]*\}")]
    private static partial Regex Placeholder();

    private static string[] Placeholders(string text) =>
        [.. Placeholder().Matches(text).Select(m => m.Groups[1].Value).Distinct().Order()];

    [Theory]
    [MemberData(nameof(Cultures))]
    public void Resources_Culture_DefinesExactlyTheEnglishKeys(string name)
    {
        // Arrange
        var culture = CultureInfo.GetCultureInfo(name);
        var english = Loc.NeutralKeys();

        // Act
        var missing = english.Where(key => string.IsNullOrWhiteSpace(Loc.GetExact(key, culture))).ToList();
        var extra = Loc.KeysOf(culture).Except(english).ToList();

        // Assert
        missing.Should().BeEmpty();
        extra.Should().BeEmpty();
    }

    [Theory]
    [MemberData(nameof(Cultures))]
    public void Resources_Culture_UsesTheSamePlaceholdersAsEnglish(string name)
    {
        // Arrange
        var culture = CultureInfo.GetCultureInfo(name);

        // Act
        var mismatched = Loc.NeutralKeys()
            .Where(key => !Placeholders(Loc.GetExact(key, CultureInfo.InvariantCulture)!)
                .SequenceEqual(Placeholders(Loc.GetExact(key, culture) ?? string.Empty)))
            .ToList();

        // Assert
        mismatched.Should().BeEmpty();
    }

    [Fact]
    public void Get_UnknownKey_ReturnsTheKey()
    {
        // Act
        var result = Loc.Get("NoSuchKey");

        // Assert
        result.Should().Be("NoSuchKey");
    }

    [Theory]
    [InlineData("zh-CN", "设置")]
    [InlineData("zh-Hans", "设置")]
    [InlineData("zh-TW", "設定")]
    [InlineData("zh-HK", "設定")]
    [InlineData("zh-Hant", "設定")]
    [InlineData("fr-FR", "Settings")]
    public void Get_UiCulture_ResolvesTheClosestLanguage(string name, string expected)
    {
        // Arrange
        var previous = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(name);
        try
        {
            // Act
            var result = Loc.Get("Settings");

            // Assert
            result.Should().Be(expected);
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    [Fact]
    public void Format_Placeholders_AreSubstituted()
    {
        // Act
        var result = Loc.Format("ProcessExitedBody", "app.exe (PID 5)");

        // Assert
        result.Should().Be("app.exe (PID 5) has already exited.");
    }

    [Fact]
    public void EnumName_ThemeAndPriority_UseResources()
    {
        // Act & Assert
        Loc.EnumName(AppTheme.Dark).Should().Be("Dark");
        Loc.EnumName(ProcessPriority.Idle).Should().Be("Low");
        Loc.EnumName(ProcessPriority.AboveNormal).Should().Be("Above normal");
    }

    [Fact]
    public void EnumName_EveryDefinedValue_HasAResource()
    {
        // Arrange
        var values = Enum.GetValues<AppTheme>().Cast<Enum>()
            .Concat(Enum.GetValues<AppLanguage>().Cast<Enum>())
            .Concat(Enum.GetValues<ProcessPriority>().Cast<Enum>());

        // Act
        var missing = values.Where(v => Loc.Get($"{v.GetType().Name}_{v}") == $"{v.GetType().Name}_{v}").ToList();

        // Assert
        missing.Should().BeEmpty();
    }
}
