namespace MemoizationBenchmarking.Primitives;

public static class SimpleStatements
{

    public static async Task Run()
    {
        var x =  Task<int>.Run(() => 1);
        var x2 =  Task<int>.Run(() => 1);
        var completedTask = await Task<int>.Run(() => 1);
        // return true;
    }
    public static bool LargerThanZero(int x)
    {
        return x > 0;
    }
    
    public static bool LargerThan(int x, int y)
    {
        return x > y;
    }
    
    public static int LargestInt(int x, int y)
    {
        return x > y ? x : y;
    }
}