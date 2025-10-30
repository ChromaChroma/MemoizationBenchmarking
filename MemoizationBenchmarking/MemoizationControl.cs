// using System.IO.MemoryMappedFiles;
// using System.Security.Cryptography;
// using System.Text.Json;
//
// namespace MemoizationBenchmarking;
//
// public class MemoizationControl
// {
//     private static readonly Dictionary<Type, bool> IsSerializableTypeDict = new();
//     private static readonly Dictionary<string, string> MemoizationDict = new();
//     private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
//     {
//         WriteIndented = true,
//         Converters = { new AllFieldsConverterFactory() }
//     };
//
//     public static T RetrieveMemoization<T>(string id, Func<T> func, Func<bool> predicate = null)
//     {
//         var typeIsSerializable = IsSerializableTypeDict.TryGetValue(typeof(T), out bool isSerializable) && isSerializable;
//         
//         if (typeIsSerializable && MemoizationDict.TryGetValue(id, out var value))
//         {
//             T? v = JsonSerializer.Deserialize<T>(value, Options);
//             if (v != null)
//             {
//                 return v;
//             }
//             else
//             {
//                 // Catch possible multiple invoke and insets below if false ^
//             }
//         }
//
//         T result = func.Invoke();
//         // Assuming null is valid result, no assumption of invocated logic.
//         // then check if type is serializable (but maybe not in memoization). If not yet checked, Check if serializable
//         if ((result == null || typeIsSerializable) && TrySerialize(result, out string serializedJson))
//         {
//             MemoizationDict.Add(id, serializedJson);
//         }
//         
//
//         return result;
//     }
//
//
//     public static string GenerateMemoizationId(string methodIdentifier, params object[] args)
//         => methodIdentifier + "__" + string.Join(":-:", GetSerializableArgs(args));
//
//
//     private static bool TrySerialize(object obj, out string serializedJson)
//     {
//         serializedJson = null;
//         if (!IsSerializableTypeDict.TryGetValue(obj.GetType(), out bool isSerializable))
//         {
//             try
//             {
//                 serializedJson = JsonSerializer.Serialize(obj, Options);
//                 IsSerializableTypeDict.Add(obj.GetType(), true);
//                 isSerializable = true;
//             }
//             catch
//             {
//                 IsSerializableTypeDict.Add(obj.GetType(), false);
//                 isSerializable = false;
//             }
//         }
//
//         return isSerializable;
//     }
//
//
//     
//     private static IEnumerable<string> GetSerializableArgs(object[] args)
//     {
//         foreach (var arg in args)
//         {
//             if (arg == null)
//             {
//                 yield return "null";
//             }
//             else if (arg is string || arg.GetType().IsPrimitive)
//             {
//                 yield return arg.ToString();
//             }
//             else
//             {
//                 if (TrySerialize(arg, out var serializedJson))
//                 {
//                     // JsonSerializer only serializes non cyclic an public fields
//                     yield return serializedJson;
//                 }
//                 // Else ignoreOR return a placeholder "non-serializable"? This at least keeps order of args.
//                 else
//                 {
//                     yield return "|non-serializable|";
//                 }
//             }
//         }
//     }
// }