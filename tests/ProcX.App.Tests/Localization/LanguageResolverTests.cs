using ProcX.App.Localization;
using ProcX.Application.Settings;

namespace ProcX.App.Tests.Localization;

public class LanguageResolverTests
{
    [Theory]
    [InlineData(AppLanguage.English, "en")]
    [InlineData(AppLanguage.SimplifiedChinese, "zh-Hans")]
    [InlineData(AppLanguage.TraditionalChinese, "zh-Hant")]
    public void Resolve_ExplicitLanguage_ReturnsItsCulture(AppLanguage language, string expected)
    {
        // Act
        var culture = LanguageResolver.Resolve(language);

        // Assert
        culture.Should().NotBeNull();
        culture!.Name.Should().Be(expected);
    }

    [Fact]
    public void Resolve_System_KeepsTheWindowsCulture()
    {
        // Act
        var culture = LanguageResolver.Resolve(AppLanguage.System);

        // Assert
        culture.Should().BeNull();
    }
}
