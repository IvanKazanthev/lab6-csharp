using System;

/// <summary>
/// Определяет объект, который умеет мяукать.
/// </summary>
public interface IMeowable
{
    /// <summary>
    /// Выполняет одно мяуканье.
    /// </summary>
    void meow();
}

/// <summary>
/// Представляет кота.
/// </summary>
public class Cat : IMeowable
{
    private string _name;

    /// <summary>
    /// Создает кота с указанным именем.
    /// </summary>
    public Cat(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя не задано.");
        }

        _name = name;
    }

    /// <summary>
    /// Возвращает текстовое представление кота.
    /// </summary>
    public override string ToString()
    {
        return "кот: " + _name;
    }

    /// <summary>
    /// Выводит одно мяуканье кота.
    /// </summary>
    public void meow()
    {
        Console.WriteLine(_name + ": мяу!");
    }

    /// <summary>
    /// Выводит заданное количество мяуканий.
    /// </summary>
    public void Meow(int count)
    {
        int i = 0;

        if (count < 1)
        {
            return;
        }

        Console.Write(_name + ": ");

        for (i = 0; i < count; i++)
        {
            Console.Write("мяу");
            if (i < count - 1)
            {
                Console.Write("-");
            }
        }

        Console.WriteLine("!");
    }
}

/// <summary>
/// Представляет робота, который умеет мяукать.
/// </summary>
public class Robot : IMeowable
{
    /// <summary>
    /// Выводит звук робота.
    /// </summary>
    public void meow()
    {
        Console.WriteLine("Робот: мяу!");
    }
}

/// <summary>
/// Считает мяуканья указанного кота.
/// </summary>
public class CountingCat : IMeowable
{
    private Cat _cat;

    /// <summary>
    /// Создает счетчик для указанного кота.
    /// </summary>
    public CountingCat(Cat cat)
    {
        _cat = cat;
        Count = 0;
    }

    /// <summary>
    /// Возвращает количество мяуканий.
    /// </summary>
    public int Count { get; private set; }

    /// <summary>
    /// Вызывает мяуканье кота и увеличивает счетчик.
    /// </summary>
    public void meow()
    {
        _cat.meow();
        Count++;
    }
}

/// <summary>
/// Содержит метод для вызова мяуканья объектов.
/// </summary>
public class Task4
{
    /// <summary>
    /// Вызывает мяуканье каждого объекта набора.
    /// </summary>
    public static void MeowAll(IMeowable[] items)
    {
        int i = 0;

        for (i = 0; i < items.Length; i++)
        {
            items[i].meow();
        }
    }
}