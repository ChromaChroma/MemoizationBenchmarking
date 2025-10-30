namespace MemoizationBenchmarking.Primitives;


public static class LocalVariables
{
    public static int Squared(int x)
    {
        var squared = x * x;
        return squared;
    }

    // // public static int Test_2(int x, ref int a, in int y, out int z)
    // public static int Test_2(int x, out int z)
    // {
    //     z = 2;
    //     return 1;
    // }
    // public static int Test_22(int x, out int z)
    // // {
    // //     int Test_2_Inner(int x, out int z)
    // //     {
    // //             z = 2;
    // //             return 1;
    // //     }
    // //     Delegate f = Test_2_Inner; 
    // //     // object[] args = new object[] { z, x }; 
    // //     object[] args = new object[] { x, null }; 
    // //     
    // //     // int result = (int)DOOO(f, args);
    // //     int result = (int)f.DynamicInvoke(args);
    // //     
    // //     z = (int)args[1]; 
    // //     return result;
    // // }
    // {
    //     int Test_2_Inner(int x, out int z)
    //     {
    //             z = 2;
    //             return 1;
    //     }

    //     Delegate f = Test_2_Inner;
    //     object[] args = new object[] { x, null };
    //     // int result = (int)DOOO(f, args);
    //     int result = (int)f.DynamicInvoke(args);
    //     z = (int)args[1]; 
    //     return result;
    // }

    public static int Cubed(int x)
    {
        var squared = x * x;
        var cubed = squared * x;
        return cubed;
    }

    public static int Cubed_2(int x)
    {
        var squared = x * x;
        var cubed = squared * x;
        return cubed;
    }

    public static T Dooo<T>(Func<T> func)
    {
        return func();
    }
    
    public static float LargeRhsExpression(int x, int y, int z)
    {
        if (z == 0)
        {
            return 0; // Avoid division by zero
        }
        var val = (float)(x * x + y * y) / (z * z);
        return val;
    }
    
    
    // public static List<int> Sum(this IEnumerable<List<int>> byteSizes)
    // {
    //     static List<int> Sum_Inner(this IEnumerable<List<int>> byteSizes)
    //     {
    //         return byteSizes.Aggregate((current, byteSize) => current + byteSize);
    //     }
    //     Delegate f = Sum_Inner; varargs = new object[] { byteSizes }; ByteSize result = (ByteSize)StrykerAMGblyRVDtxxJ9B.MemoizationControl.RetrieveMemoization<ByteSize>(StrykerAMGblyRVDtxxJ9B.MemoizationControl.GenerateMemoizationId("15,8__public static ByteSize ByteSizeLib.EnumerableExtensions.Sum(IEnumerable<ByteSize> byteSizes)__RETURN", new object[] { byteSizes }), f, () => { return StrykerAMGblyRVDtxxJ9B.MutantControl.AnyActive(new string[] { "305", "306" }); }, args); return result;
    // }
}