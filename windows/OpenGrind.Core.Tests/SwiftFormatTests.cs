namespace OpenGrind.Core.Tests;

/// `String(format: "%.1f", x)`: the expected texts are what Swift on a Mac printed for each number.
public class SwiftFormatTests
{
    public static TheoryData<double, string> Cases => new()
    {
        { 0.25, "0.2" }, { 0.75, "0.8" }, { 1.25, "1.2" }, { 1.75, "1.8" }, { 2.25, "2.2" }, { 0.35, "0.3" }, { 0.15, "0.1" },
        { 2.5, "2.5" }, { 0.05, "0.1" }, { 1.0, "1.0" }, { 0.0, "0.0" }, { 12.349, "12.3" }, { 0.4999, "0.5" }, { -0.25, "-0.2" },
        { -0.75, "-0.8" }, { 1234.5, "1234.5" }, { 0.125, "0.1" }, { 0.45, "0.5" },
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public void FixedOneRoundsAnExactHalfToEven(double x, string expected) => Assert.Equal(expected, SwiftFormat.Fixed1(x));
}
