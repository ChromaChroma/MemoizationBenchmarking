using FluentAssertions;
using JetBrains.Annotations;
using MemoizationBenchmarking.Primitives;
using Xunit;

namespace MemoizationBenchmarking.Test.Primitives;

[TestSubject(typeof(ObjectWithPrimitiveState))]
public class ObjectWithPrimitiveStateTest
{
    #region ArithmeticSumSeriesOfCounter
    public static IEnumerable<object[]>  ArithmeticSumSeriesOfCounter_TheoryData()
    {
        return new List<object[]>
        {
            new object[] { 0, 0},
            new object[] {1, 1},
            new object[] {2, 3},
            new object[] {3, 6},
            new object[] {4, 10}
        };
    }

    [Theory]
    [MemberData(nameof(ArithmeticSumSeriesOfCounter_TheoryData))]
    public void ArithmeticSumSeriesOfCounter_ShouldBe(int initialCounter, int expected)
    {
        var sut = new ObjectWithPrimitiveState();
        sut.counter = initialCounter;

        sut.ArithmeticSumSeriesOfCounter().Should().Be(expected);
    }
    
    
    [Theory]
    [MemberData(nameof(ArithmeticSumSeriesOfCounter_TheoryData))]
    public void ArithmeticSumSeriesOfCounter_ShouldStaySame(int initialCounter, int expected)
    {
        var sut = new ObjectWithPrimitiveState();
        sut.counter = initialCounter;

        var res1 = sut.ArithmeticSumSeriesOfCounter();
        var res2 = sut.ArithmeticSumSeriesOfCounter();
        
        res1.Should().Be(expected);
        res2.Should().Be(expected);
        res2.Should().Be(res1);
    }
    
    [Theory]
    [MemberData(nameof(ArithmeticSumSeriesOfCounter_TheoryData))]
    public void ArithmeticSumSeriesOfCounter_ShouldChange(int initialCounter, int expected)
    {
        var sut = new ObjectWithPrimitiveState();
        sut.counter = initialCounter;

        var res1 = sut.ArithmeticSumSeriesOfCounter();
        sut.IncreaseCounter();
        var res2 = sut.ArithmeticSumSeriesOfCounter();
        
        res1.Should().Be(expected);
        res2.Should().Be(expected + initialCounter + 1);
        res2.Should().NotBe(res1);
        res2.Should().BeGreaterThan(res1);
        (res2 - res1).Should().Be(initialCounter + 1);
    }
    #endregion
    
    #region ArithmeticSumSeriesOfCounterPlusInt
    public static IEnumerable<object[]>  ArithmeticSumSeriesOfCounterPlusInt_TheoryData()
    {
        return new List<object[]>
        {
            new object[] { 0, 0, 0 },
            new object[] { 1, -1, 0 },
            new object[] { 1, 0, 1 },
            new object[] { 0, 1, 1 },
            new object[] { 2, -1, 2 },
            new object[] { 2, 0, 3 },
            new object[] { 2, 1, 4 },
            new object[] { 2, 2, 5 },
            new object[] { 3, -1, 5 },
            new object[] { 3, 0, 6 },
            new object[] { 3, 1, 7 },
            new object[] { 3, 2, 8 },
            new object[] { 4, -1, 9 },
            new object[] { 4, 0, 10 },
            new object[] { 4, 1, 11 },
            new object[] { 4, 2, 12 }
        };
    }
    
    [Theory]
    [MemberData(nameof(ArithmeticSumSeriesOfCounterPlusInt_TheoryData))]
    public void ArithmeticSumSeriesOfCounterPlusInt_ShouldBe(int initialCounter, int additionalInt, int expected)
    {
        var sut = new ObjectWithPrimitiveState();
        sut.counter = initialCounter;

        sut.ArithmeticSumSeriesOfCounterPlusInt(additionalInt).Should().Be(expected);
    }
    
    [Theory]
    [MemberData(nameof(ArithmeticSumSeriesOfCounterPlusInt_TheoryData))]
    public void ArithmeticSumSeriesOfCounterPlusInt_ShouldStaySame(int initialCounter, int additionalInt, int expected)
    {
        var sut = new ObjectWithPrimitiveState();
        sut.counter = initialCounter;

        

        var res1 = sut.ArithmeticSumSeriesOfCounterPlusInt(additionalInt);
        var res2 = sut.ArithmeticSumSeriesOfCounterPlusInt(additionalInt);
        
        res1.Should().Be(expected);
        res2.Should().Be(expected);
        res2.Should().Be(res1);
    }
    
    [Theory]
    [MemberData(nameof(ArithmeticSumSeriesOfCounterPlusInt_TheoryData))]
    public void ArithmeticSumSeriesOfCounterPlusInt_ShouldChange(int initialCounter, int additionalInt, int expected)
    {
        var sut = new ObjectWithPrimitiveState();
        sut.counter = initialCounter;

        var res1 = sut.ArithmeticSumSeriesOfCounterPlusInt(additionalInt);
        sut.IncreaseCounter();
        var res2 = sut.ArithmeticSumSeriesOfCounterPlusInt(additionalInt);
        
        res1.Should().Be(expected);
        res2.Should().Be(expected + initialCounter + 1);
        res2.Should().NotBe(res1);
        res2.Should().BeGreaterThan(res1);
        (res2 - res1).Should().Be(initialCounter + 1);
    }

    #endregion
}