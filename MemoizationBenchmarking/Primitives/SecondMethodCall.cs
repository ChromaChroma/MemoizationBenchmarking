namespace MemoizationBenchmarking.Primitives;

public class SecondMethodCall
{
    public int GetSum(int x)
    {
        object[] args = new object[] { x };
        return x + x;
    }

    public int GetSumIndirect(int x)
    {
        return GetSum(x);
    }
}

// public class SecondMethodCall
// {
//     public int GetSum(int x)
//     {
//         int GetSum_Inner(int x)
//         {
//             return x + x;
//         }
//
//         Delegate f = GetSum_Inner;
//         object[] args = new object[] { x };
//         int result = (int)StrykerOWvZWTwLTJUXeGs.MemoizationControl.RetrieveMemoization<int>(
//             StrykerOWvZWTwLTJUXeGs.MemoizationControl.GenerateMemoizationId(
//                 "4,4__public int MemoizationBenchmarking.Primitives.SecondMethodCall.GetSum(int x)__RETURN",
//                 new object[] { x, this }), f,
//             () => { return StrykerOWvZWTwLTJUXeGs.MutantControl.AnyActive(new string[] { "38", "39" }); }, args);
//         return result;
//     }
//
//     public int GetSumIndirect(int x)
//     {
//         int GetSumIndirect_Inner(int x)
//         {
//             return GetSum(x);
//         }
//
//         Delegate f = GetSumIndirect_Inner;
//         object[] args = new object[] { x };
//         int result = (int)StrykerOWvZWTwLTJUXeGs.MemoizationControl.RetrieveMemoization<int>(
//             StrykerOWvZWTwLTJUXeGs.MemoizationControl.GenerateMemoizationId(
//                 "9,4__public int MemoizationBenchmarking.Primitives.SecondMethodCall.GetSumIndirect(int x)__RETURN",
//                 new object[] { x, this }), f,
//             () => { return StrykerOWvZWTwLTJUXeGs.MutantControl.AnyActive(new string[] { "40" }); }, args);
//         return result;
//     }
// }