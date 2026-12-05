using System;
using System.Collections.Generic;

/// <summary>
/// Запускает лабораторную работу номер 6.
/// </summary>
public class Program
{
    /// <summary>
    /// Показывает меню и запускает выбранное задание.
    /// </summary>
    public static void Main()
    {
        string choice = "";

        while (choice != "0")
        {
            Console.WriteLine();
            Console.WriteLine("ЛАБОРАТОРНАЯ РАБОТА №6");
            Console.WriteLine("1. Калькулятор");
            Console.WriteLine("2. Расширяющие методы");
            Console.WriteLine("3. Анонимные типы");
            Console.WriteLine("4. Кот");
            Console.WriteLine("5. Дроби");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите задание: ");
            choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    RunTask1();
                    break;
                case "2":
                    RunTask2();
                    break;
                case "3":
                    RunTask3();
                    break;
                case "4":
                    RunTask4();
                    break;
                case "5":
                    RunTask5();
                    break;
                case "0":
                    Console.WriteLine("Работа завершена.");
                    break;
                default:
                    Console.WriteLine("Неверный пункт меню.");
                    break;
            }
        }
    }

    /// <summary>
    /// Запускает демонстрацию делегатов.
    /// </summary>
    private static void RunTask1()
    {
        int a = ReadInt("Введите первое число: ");
        int b = ReadInt("Введите второе число: ");
        MathOperation add = Task1.Add;
        MathOperation sub = Task1.Subtract;
        MathOperation mul = Task1.Multiply;

        Console.WriteLine("Сложение: " + add(a, b));
        Console.WriteLine("Вычитание: " + sub(a, b));
        Console.WriteLine("Умножение: " + mul(a, b));
        Console.WriteLine("Calculate: " +
            Task1.Calculate(a, b, add));
        Console.WriteLine("Calculate: " +
            Task1.Calculate(a, b, sub));
        Console.WriteLine("Calculate: " +
            Task1.Calculate(a, b, mul));
    }

    /// <summary>
    /// Запускает демонстрацию расширяющих методов.
    /// </summary>
    private static void RunTask2()
    {
        string value = "";
        List<int> numbers = new List<int>();
        int count = 0;
        int i = 0;

        Console.Write("Введите строку: ");
        value = Console.ReadLine() ?? "";

        Console.WriteLine(value.IsPalindrome()
            ? "Это палиндром."
            : "Это не палиндром.");

        count = ReadPositiveInt("Количество чисел: ");

        for (i = 0; i < count; i++)
        {
            numbers.Add(ReadInt("Введите число: "));
        }

        Console.WriteLine("Сумма четных: " + numbers.SumEven());
    }

    /// <summary>
    /// Запускает демонстрацию анонимных типов.
    /// </summary>
    private static void RunTask3()
    {
        Book book = new Book("Мастер и Маргарита",
            "Михаил Булгаков", 1967);
        var shortBook = new { book.Title, book.Author };
        Random random = new Random();
        var points = new[]
        {
            new { X = random.Next(1, 101),
                Y = random.Next(1, 101) },
            new { X = random.Next(1, 101),
                Y = random.Next(1, 101) },
            new { X = random.Next(1, 101),
                Y = random.Next(1, 101) },
            new { X = random.Next(1, 101),
                Y = random.Next(1, 101) },
            new { X = random.Next(1, 101),
                Y = random.Next(1, 101) }
        };
        int i = 0;

        Console.WriteLine("Книга: " + shortBook.Title);
        Console.WriteLine("Автор: " + shortBook.Author);
        Console.WriteLine("Координаты:");

        for (i = 0; i < points.Length; i++)
        {
            Console.WriteLine("X = " + points[i].X +
                ", Y = " + points[i].Y);
        }
    }

    /// <summary>
    /// Запускает демонстрацию интерфейса мяуканья.
    /// </summary>
    private static void RunTask4()
    {
        Cat barsik = new Cat("Барсик");
        Cat murzik = new Cat("Мурзик");
        Robot robot = new Robot();
        CountingCat counted = new CountingCat(barsik);
        IMeowable[] items = new IMeowable[3];

        Console.WriteLine(barsik);
        barsik.meow();
        barsik.Meow(3);

        items[0] = murzik;
        items[1] = robot;
        items[2] = counted;

        Task4.MeowAll(items);
        Console.WriteLine("Барсик мяукнул через счетчик: " +
            counted.Count);
    }

    /// <summary>
    /// Запускает демонстрацию операций с дробями.
    /// </summary>
    private static void RunTask5()
    {
        Fraction f1 = new Fraction(1, 3);
        Fraction f2 = new Fraction(2, 3);
        Fraction f3 = new Fraction(1, 2);
        Fraction result = new Fraction(0, 1);
        Fraction copy = (Fraction)f1.Clone();
        CachedFraction cached = new CachedFraction(1, 4);

        result = f1 + f2;
        Console.WriteLine(f1 + " + " + f2 + " = " + result);
        result = f1 - f2;
        Console.WriteLine(f1 + " - " + f2 + " = " + result);
        result = f1 * f2;
        Console.WriteLine(f1 + " * " + f2 + " = " + result);
        result = f1 / f2;
        Console.WriteLine(f1 + " / " + f2 + " = " + result);
        result = f1 + 5;
        Console.WriteLine(f1 + " + 5 = " + result);
        result = 5 - f1;
        Console.WriteLine("5 - " + f1 + " = " + result);
        result = (f1 + f2) / f3 - 5;
        Console.WriteLine("(f1 + f2) / f3 - 5 = " + result);
        Console.WriteLine("Дроби равны: " + f1.Equals(copy));
        Console.WriteLine("Копия: " + copy);
        Console.WriteLine("Значение с кэшем:");
        Console.WriteLine(cached.GetValue());
    }

    /// <summary>
    /// Считывает целое число с повторным запросом.
    /// </summary>
    private static int ReadInt(string message)
    {
        int number = 0;

        Console.Write(message);
        while (!int.TryParse(Console.ReadLine(), out number))
        {
            Console.Write("Введите целое число: ");
        }

        return number;
    }

    /// <summary>
    /// Считывает положительное целое число.
    /// </summary>
    private static int ReadPositiveInt(string message)
    {
        int number = 0;

        Console.Write(message);
        while (!int.TryParse(Console.ReadLine(), out number)
            || number < 1)
        {
            Console.Write("Введите число больше нуля: ");
        }

        return number;
    }
}