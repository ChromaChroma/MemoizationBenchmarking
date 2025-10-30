// using System.Text.Json;
//
// namespace MemoizationBenchmarking.Objects;
//
// public class SimpleObjectReturnWithLaterStateChanges
// {
//     public class SimpleClass
//     {
//         public int Value { get; set; }
//     }
//
//     public SimpleClass GetSimpleClassWithValue(int x)
//     {
//         // return MemoizationControl.RetrieveMemoization(
//         //     MemoizationControl.GenerateMemoizationId($"12__public SimpleClass GetSimpleClassWithValue(int x)__RETURN__{x.ToString()}"),
//         //     () => new SimpleClass { Value = x }
//         // );
//         return new SimpleClass { Value = x };
//     }
//
//     public int DoSimpleClassWithValue(int x)
//     {
//         int y = 2 * 2;
//
//         var res = GetSimpleClassWithValue(x);
//         res.Value += 1;
//         var res2 = GetSimpleClassWithValue(x);
//
//         return res.Value != res2.Value ? y : 0;
//     }
//
//
// }