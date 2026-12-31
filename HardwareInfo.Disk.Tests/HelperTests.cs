namespace HardwareInfo.Disk;

public sealed class HelperTests
{
    [Theory]
    [InlineData(308, 35)]
    [InlineData(273, 0)]
    [InlineData(268, -5)]
    [InlineData(0, Int16.MinValue)]
    public void KelvinIsConvertedToCelsius(ushort value, short expected) =>
        Assert.Equal(expected, Helper.KelvinToCelsius(value));
}
