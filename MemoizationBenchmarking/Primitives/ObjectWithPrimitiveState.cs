namespace MemoizationBenchmarking.Primitives;

// public class MyClass
// {
//     public int value;
// }
public class ObjectWithPrimitiveState
{
    public int counter = 0;

    // Void method, Changing state (primitive)
    public void IncreaseCounter()
    {
        counter++;
    }

    public int ArithmeticSumSeriesOfCounter()
    {
        // MyClass.value = counter;
        int j = 0; //(new MyClass().value = 2);
        for (int i = 0; i <= counter; i++)
        {
            j = j + i;
        }

        return j;
    }

    public int ArithmeticSumSeriesOfCounterPlusInt(int x)
    {
        int j = 0;
        for (int i = 0; i <= counter; i++)
        {
            j = j + i;
        }

        j = j + x;

        return j;
    }
    
}