using System.Collections.Generic;

/// <summary>
/// Содержит расширяющие методы для строк и списков.
/// </summary>
public static class Task2
{
    /// <summary>
    /// Проверяет, является ли строка палиндромом.
    /// </summary>
    public static bool IsPalindrome(this string value)
    {
        int left = 0;
        int right = value.Length - 1;

        while (left < right)
        {
            if (value[left] != value[right])
            {
                return false;
            }

            left++;
            right--;
        }

        return true;
    }

    /// <summary>
    /// Возвращает сумму четных чисел списка.
    /// </summary>
    public static int SumEven(this List<int> numbers)
    {
        int sum = 0;
        int i = 0;

        for (i = 0; i < numbers.Count; i++)
        {
            if (numbers[i] % 2 == 0)
            {
                sum += numbers[i];
            }
        }

        return sum;
    }
}