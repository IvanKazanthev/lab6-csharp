/// <summary>
/// Делегат математической операции.
/// </summary>
public delegate int MathOperation(int a, int b);

/// <summary>
/// Содержит методы математических операций.
/// </summary>
public class Task1
{
    /// <summary>
    /// Складывает два числа.
/// </summary>
    public static int Add(int a, int b)
    {
        return a + b;
    }

    /// <summary>
    /// Вычитает второе число из первого.
/// </summary>
    public static int Subtract(int a, int b)
    {
        return a - b;
    }

    /// <summary>
    /// Умножает два числа.
/// </summary>
    public static int Multiply(int a, int b)
    {
        return a * b;
    }

    /// <summary>
    /// Вызывает переданную математическую операцию.
/// </summary>
    public static int Calculate(
        int a, int b, MathOperation operation)
    {
        return operation(a, b);
    }
}