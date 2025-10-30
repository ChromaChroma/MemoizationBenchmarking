// using FluentAssertions;
// using JetBrains.Annotations;
// using MemoizationBenchmarking.Objects;
// using Xunit;
//
// namespace MemoizationBenchmarking.Test.Objects;
//
// [TestSubject(typeof(SimpleObjectReturnWithLaterStateChanges))]
// public class SimpleObjectReturnWithLaterStateChangesTest
// {
//     [Theory]
//     [InlineData(-1)]
//     [InlineData(0)]
//     [InlineData(1)]
//     public void GetSimpleClassWithValue_ReturnsSimpleClassWithValue(int x)
//     {
//         var sut = new SimpleObjectReturnWithLaterStateChanges();
//
//         var res = sut.GetSimpleClassWithValue(x);
//
//         res.Should().BeEquivalentTo(new SimpleObjectReturnWithLaterStateChanges.SimpleClass { Value = x });
//     }
//
//     [Theory]
//     [InlineData(-1)]
//     [InlineData(0)]
//     [InlineData(1)]
//     public void GetSimpleClassWithValueTwice_AreEqual(int x)
//     {
//         var sut = new SimpleObjectReturnWithLaterStateChanges();
//
//         var res = sut.GetSimpleClassWithValue(x);
//         var res2 = sut.GetSimpleClassWithValue(x);
//
//         res.Should().BeEquivalentTo(new SimpleObjectReturnWithLaterStateChanges.SimpleClass { Value = x });
//         res2.Should().BeEquivalentTo(new SimpleObjectReturnWithLaterStateChanges.SimpleClass { Value = x });
//         res.Should().BeEquivalentTo(res2);
//     }
//
//     [Theory]
//     [InlineData(-1)]
//     [InlineData(0)]
//     [InlineData(1)]
//     public void GetSimpleClassWithValueTwice_ChangingObjectStateInBetween_AreEqual(int x)
//     {
//         var sut = new SimpleObjectReturnWithLaterStateChanges();
//
//         var res = sut.GetSimpleClassWithValue(x);
//         res.Value += 1;
//         var res2 = sut.GetSimpleClassWithValue(x);
//
//         res.Should().BeEquivalentTo(new SimpleObjectReturnWithLaterStateChanges.SimpleClass { Value = x + 1 });
//         res2.Should().BeEquivalentTo(new SimpleObjectReturnWithLaterStateChanges.SimpleClass { Value = x });
//         res.Should().NotBeEquivalentTo(res2);
//     }
//     
//     [Theory]
//     [InlineData(1)]
//     [InlineData(2)]
//     [InlineData(3)]
//     public void DoSimpleClassWithValue_ReturnsExpectedValue(int x)
//     {
//         var sut = new SimpleObjectReturnWithLaterStateChanges();
//
//         var res = sut.DoSimpleClassWithValue(1);
//
//         res.Should().Be(4);
//     }
// }