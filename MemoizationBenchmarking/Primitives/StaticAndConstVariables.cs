namespace MemoizationBenchmarking.Primitives;

public static class StaticAndConstVariables
{
    private const int Multiplier = 2;

    public static int MultByTwoConst(int x)
    {
        var val = x * Multiplier;
        return val;
    }
    
    private static int _multiplierStatic = 2;
    public static int MultByTwoStatic(int x)
    {
        var val = x * _multiplierStatic;
        return val;
    }
}