using System;

delegate int MathOperation(int a, int b);

public class MathOperations
{
    public static int Add(int a, int b) => a + b;
    public static int Multiply(int a, int b) => a * b;

    public static void Run()
    {
        MathOperation addOp = Add;
        MathOperation multiplyOp = Multiply;

        Console.WriteLine($"Sum = {addOp(10, 5)}");
        Console.WriteLine($"Product = {multiplyOp(10, 5)}");
    }
}
