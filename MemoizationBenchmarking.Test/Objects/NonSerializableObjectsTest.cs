// using System.Text.Json;
// using FluentAssertions;
// using JetBrains.Annotations;
// using MemoizationBenchmarking.Objects;
// using Xunit;
//
// namespace MemoizationBenchmarking.Test.Objects;
//
// [TestSubject(typeof(NonSerializableObjects))]
// public class NonSerializableObjectsTest
// {
//
//     // [Fact]
//     // public void METHOD()
//     // {
//     //     var sut = new NonSerializableObjects.SerializableClass([0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08]);
//     //     var sut2 = new NonSerializableObjects.NotSerializableClass([0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08]);
//     //     
//     //     var res = JsonSerializer.Serialize(sut);
//     //
//     //     res.Should().NotBeNullOrEmpty();
//     // }
//
//     [Fact]
//     public void NonSerializableObject_ShouldBeLengthOfByteArray()
//     {
//         var sut = new NonSerializableObjects();
//         byte[] bytes = [0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08];
//         var expectedLength = bytes.Length;
//
//         var len = sut.LengthOfNotSerializableClass(bytes);
//
//         len.Should().Be(expectedLength);
//     }
// }