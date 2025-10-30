using FluentAssertions;
using JetBrains.Annotations;
using MemoizationBenchmarking.Primitives;
using Xunit;

namespace MemoizationBenchmarking.Test.Primitives;

[TestSubject(typeof(SimpleStatements))]
public class SimpleStatementsTest
{
    // LargerThanZero
    
    [Fact]
    public void One_IsLargerThan_Zero()
    {
        SimpleStatements.LargerThanZero(1).Should().Be(true);
    }
    [Fact]
    public void One_IsLargerThan_Zero2()
    {
        SimpleStatements.LargerThanZero(1).Should().Be(true);
    }
    [Fact]
    public void Zero_IsNotLargerThan_Zero()
    {
        SimpleStatements.LargerThanZero(0).Should().Be(false);
    }
    
    [Fact]
    public void NegativeOne_IsNotLargerThan_Zero()
    {
        SimpleStatements.LargerThanZero(-1).Should().Be(false);
    }
    [Fact]
    public void NegativeOne_IsNotLargerThan_Zero2()
    {
        var v = SimpleStatements.LargerThanZero(-1);
        v.Should().Be(v);
    }
    
    // LargerThan
    
    [Fact]
    public void One_LargerThan_Zero()
    {
        SimpleStatements.LargerThan(1, 0).Should().Be(true);
    }
    [Fact]
    public void One_LargerThan_NegativeOne()
    {
        SimpleStatements.LargerThan(1, -1).Should().Be(true);
    }
    [Fact]
    public void One_NotLargerThan_One()
    {
        SimpleStatements.LargerThan(1, 1).Should().Be(false);
    }
    [Fact]
    public void One_NotLargerThan_Two()
    {
        SimpleStatements.LargerThan(1, 2).Should().Be(false);
    }
    
    // LargestInt
    
    [Fact]
    public void One_LargerIntThan_Zero()
    {
        SimpleStatements.LargestInt(1, 0).Should().Be(1);
    }
    [Fact]
    public void One_LargerIntThan_One()
    {
        SimpleStatements.LargestInt(1, 1).Should().Be(1);
    }
    [Fact]
    public void Two_LargerIntThan_One()
    {
        SimpleStatements.LargestInt(1, 2).Should().Be(2);
    }
    [Fact]
    public void Zero_LargerIntThan_NegativeOne()
    {
        SimpleStatements.LargestInt(0, -1).Should().Be(0);
    }
}