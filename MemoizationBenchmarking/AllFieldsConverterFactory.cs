// using System;
// using System.Text.Json;
// using System.Text.Json.Serialization;
// using MemoizationBenchmarking;
//
// public class AllFieldsConverterFactory : JsonConverterFactory
// {
//     public override bool CanConvert(Type typeToConvert)
//     {
//         // Only handle reference types with parameterless constructors
//         return typeToConvert.IsClass && typeToConvert.GetConstructor(Type.EmptyTypes) != null;
//     }
//
//     public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
//     {
//         // Create the generic converter type
//         var converterType = typeof(AllFieldsConverter<>).MakeGenericType(typeToConvert);
//         return (JsonConverter)Activator.CreateInstance(converterType)!;
//     }
// }