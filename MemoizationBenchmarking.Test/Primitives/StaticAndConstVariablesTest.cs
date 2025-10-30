using FluentAssertions;
using JetBrains.Annotations;
using MemoizationBenchmarking.Primitives;
using Xunit;

namespace MemoizationBenchmarking.Test.Primitives;

[TestSubject(typeof(StaticAndConstVariables))]
public class StaticAndConstVariablesTest
{
    [Theory]
    [InlineData(-1, -2)]
    [InlineData(0, 0)]
    [InlineData(1, 2)]
    [InlineData(2, 4)]
    public void MultByTwoConst_Correct(int x, int expected)
    {
        StaticAndConstVariables.MultByTwoConst(x).Should().Be(expected);
    }

    [Theory]
    [InlineData(-1, -2)]
    [InlineData(0, 0)]
    [InlineData(1, 2)]
    [InlineData(2, 4)]
    public void MultByTwoStatic_Correct(int x, int expected)
    {
        StaticAndConstVariables.MultByTwoStatic(x).Should().Be(expected);
    }
}