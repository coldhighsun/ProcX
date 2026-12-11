using System.Globalization;
using ProcX.App.Converters;
using ProcX.Domain.Processes;

namespace ProcX.App.Tests.Converters;

public class EnumNameConverterTests
{
    [Theory]
    [InlineData(ProcessPriority.Idle, "Low")]
    [InlineData(ProcessPriority.BelowNormal, "Below normal")]
    [InlineData(ProcessPriority.Normal, "Normal")]
    [InlineData(ProcessPriority.AboveNormal, "Above normal")]
    [InlineData(ProcessPriority.High, "High")]
    [InlineData(ProcessPriority.Realtime, "Realtime")]
    public void Convert_Priority_MatchesWindowsToolNames(ProcessPriority priority, string expected)
    {
        // Arrange
        var converter = new EnumNameConverter();

        // Act
        var result = converter.Convert(priority, typeof(string), null!, CultureInfo.InvariantCulture);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void Convert_NotAnEnum_ReturnsNull()
    {
        // Act
        var result = new EnumNameConverter().Convert("x", typeof(string), null!, CultureInfo.InvariantCulture);

        // Assert
        result.Should().BeNull();
    }
}
