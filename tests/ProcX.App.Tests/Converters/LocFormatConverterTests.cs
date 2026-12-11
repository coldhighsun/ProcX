using System.Globalization;
using ProcX.App.Converters;

namespace ProcX.App.Tests.Converters;

public class LocFormatConverterTests
{
    [Fact]
    public void Convert_ProcessCount_UsesLocalizedFormat()
    {
        // Act
        var result = new LocFormatConverter().Convert(42, typeof(string), "StatusProcesses", CultureInfo.InvariantCulture);

        // Assert
        result.Should().Be("Processes: 42");
    }

    [Fact]
    public void Convert_CpuPercent_RoundsToWholeNumber()
    {
        // Act
        var result = new LocFormatConverter().Convert(12.6, typeof(string), "StatusCpu", CultureInfo.InvariantCulture);

        // Assert
        result.Should().Be("CPU: 13%");
    }

    [Fact]
    public void Convert_NoKey_ReturnsNull()
    {
        // Act
        var result = new LocFormatConverter().Convert(1, typeof(string), null!, CultureInfo.InvariantCulture);

        // Assert
        result.Should().BeNull();
    }
}
