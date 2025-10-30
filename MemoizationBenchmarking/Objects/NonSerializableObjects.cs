// using System.Diagnostics;
// using System.Security.Cryptography;
// using System.Text.Json;
// using MemoizationBenchmarking.Collections;
//
// namespace MemoizationBenchmarking.Objects;
//
// public class NonSerializableObjects
// {
//     [Serializable]
//     public class SerializableClass(byte[] data)
//     {
//         public byte[] Value { get; set; } = data;
//     }
//     
//     public class NotSerializableClass
//     {
//         public Stream Stream { get; set; }
//
//         public NotSerializableClass()
//         {
//         }
//         public NotSerializableClass(byte[] data)
//         {
//             Stream = new MemoryStream(data);
//         }
//     }
//
//     public long LengthOfNotSerializableClass(byte[] data)
//     {
//         var val = new NotSerializableClass(data);
//         return val.Stream.Length;
//     }
//     
//     
// }