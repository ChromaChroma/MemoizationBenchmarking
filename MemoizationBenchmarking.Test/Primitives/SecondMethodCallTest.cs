using FluentAssertions;
using JetBrains.Annotations;
using MemoizationBenchmarking.Primitives;
using Xunit;

namespace MemoizationBenchmarking.Test.Primitives;

[TestSubject(typeof(SecondMethodCall))]
public class SecondMethodCallTest
{
    [Fact]
    public void Zero_Sum_IsZero()
    {
        new SecondMethodCall().GetSumIndirect(0).Should().Be(0);
    }
    [Fact]
    public void One_Sum_IsTwo()
    {
        new SecondMethodCall().GetSumIndirect(1).Should().Be(2);
    } 
    [Fact]
    public void One_Sum_IsTwo2()
    {
        new SecondMethodCall().GetSumIndirect(1).Should().Be(2);
    }
    [Fact]
    public void Two_Sum_IsFour()
    {
        new SecondMethodCall().GetSumIndirect(2).Should().Be(4);
    }
}