using FluentAssertions;
using JetBrains.Annotations;
using MemoizationBenchmarking.Primitives;
using Xunit;

namespace MemoizationBenchmarking.Test.Primitives;

[TestSubject(typeof(LocalVariables))]
public class LocalVariablesTest
{
    [Theory]
    [InlineData(-2, 4)]
    [InlineData(-1, 1)]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(2, 4)]
    [InlineData(3, 9)]
    public void Squared_Correct(int x, int expected)
    {
        LocalVariables.Squared(x).Should().Be(expected);
    }
    
    [Theory]
    [InlineData(-2, -8)]
    [InlineData(-1, -1)]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(2, 8)]
    [InlineData(3, 27)]
    public void Cubed_Correct(int x, int expected)
    {
        LocalVariables.Cubed(x).Should().Be(expected);
    }

    [Theory]
    [InlineData(1, 1, -1, 2)]
    [InlineData(1, 0, -1, 1)]
    [InlineData(0, 1, -1, 1)]
    [InlineData(0, 0, -1, 0.0)]
    [InlineData(0, 0, 0, 0.0)]
    [InlineData(0, 1, 0, 0.0)]
    [InlineData(1, 0, 0, 0.0)]
    [InlineData(1, 1, 0, 0.0)]
    [InlineData(1, 1, 1, 2.0)]
    [InlineData(2, 1, 1, 5.0)]
    [InlineData(2, 2, 1, 8.0)]
    [InlineData(1, 1, 2, 0.5)]
    [InlineData(1, 2, 2, 1.25)]
    [InlineData(2, 2, 2, 2.0)]
    public void LargeRhs_Correct(int x, int y, int z, float expected)
    {
        LocalVariables.LargeRhsExpression(x, y, z).Should().Be(expected);
    }

    // [Fact]
    // public void TT()
    // {
    //     LocalVariables.Test_22(9, out var z).Should().Be(1);
    //     z.Should().Be(2);

    // }
}