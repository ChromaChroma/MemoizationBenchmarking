//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
// using System;
// using System.Text.Json;
// using System.Text.Json.Serialization;
// using System.Reflection;
//
// namespace MemoizationBenchmarking;
// public class AllFieldsConverter<T> : JsonConverter<T> where T : new()
// {
//     public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
//     {
//         if (reader.TokenType != JsonTokenType.StartObject)
//             throw new JsonException();
//
//         var obj = new T();
//         var fields = typeof(T).GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
//
//         while (reader.Read())
//         {
//             if (reader.TokenType == JsonTokenType.EndObject)
//                 return obj;
//
//             if (reader.TokenType == JsonTokenType.PropertyName)
//             {
//                 string fieldName = reader.GetString();
//                 reader.Read();
//
//                 var field = Array.Find(fields, f => f.Name == fieldName);
//                 if (field != null)
//                 {
//                     object value = JsonSerializer.Deserialize(ref reader, field.FieldType, options);
//                     field.SetValue(obj, value);
//                 }
//                 else
//                 {
//                     reader.Skip(); // skip unknown fields
//                 }
//             }
//         }
//
//         throw new JsonException("Incomplete JSON object");
//     }
//
//     public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
//     {
//         writer.WriteStartObject();
//         var fields = typeof(T).GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
//         foreach (var field in fields)
//         {
//             writer.WritePropertyName(field.Name);
//             var fieldValue = field.GetValue(value);
//             JsonSerializer.Serialize(writer, fieldValue, field.FieldType, options);
//         }
//         writer.WriteEndObject();
//     }
// }