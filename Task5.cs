using System;

/// <summary>
/// Определяет операции для работы с дробью.
/// </summary>
public interface IFraction
{
    /// <summary>
    /// Возвращает вещественное значение дроби.
    /// </summary>
    double GetValue();

    /// <summary>
    /// Устанавливает числитель дроби.
    /// </summary>
    void SetNumerator(int value);

    /// <summary>
    /// Устанавливает знаменатель дроби.
    /// </summary>
    void SetDenominator(int value);
}

/// <summary>
/// Представляет обыкновенную дробь.
/// </summary>
public class Fraction : ICloneable, IFraction
{
    protected int _numerator;
    protected int _denominator;

    /// <summary>
    /// Создает дробь с заданными числителем и знаменателем.
    /// </summary>
    public Fraction(int numerator, int denominator)
    {
        if (denominator == 0)
        {
            throw new ArgumentException(
                "Знаменатель равен нулю.");
        }

        if (denominator < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }

        _numerator = numerator;
        _denominator = denominator;
    }

    /// <summary>
    /// Устанавливает числитель дроби.
    /// </summary>
    public virtual void SetNumerator(int value)
    {
        _numerator = value;
    }

    /// <summary>
    /// Устанавливает знаменатель дроби.
    /// </summary>
    public virtual void SetDenominator(int value)
    {
        if (value == 0)
        {
            throw new ArgumentException(
                "Знаменатель равен нулю.");
        }

        if (value < 0)
        {
            _numerator = -_numerator;
            value = -value;
        }

        _denominator = value;
    }

    /// <summary>
    /// Возвращает вещественное значение дроби.
    /// </summary>
    public virtual double GetValue()
    {
        return (double)_numerator / _denominator;
    }

    /// <summary>
    /// Возвращает дробь в виде строки.
    /// </summary>
    public override string ToString()
    {
        return _numerator + "/" + _denominator;
    }

    /// <summary>
    /// Сравнивает дроби по числителю и знаменателю.
    /// </summary>
    public override bool Equals(object obj)
    {
        Fraction other = obj as Fraction;

        if (other == null)
        {
            return false;
        }

        return _numerator == other._numerator
            && _denominator == other._denominator;
    }

    /// <summary>
    /// Возвращает хеш-код дроби.
    /// </summary>
    public override int GetHashCode()
    {
        return HashCode.Combine(_numerator, _denominator);
    }

    /// <summary>
    /// Создает копию дроби.
    /// </summary>
    public object Clone()
    {
        return new Fraction(_numerator, _denominator);
    }

    /// <summary>
    /// Складывает две дроби.
    /// </summary>
    public static Fraction operator +(Fraction a, Fraction b)
    {
        return new Fraction(
            a._numerator * b._denominator
            + b._numerator * a._denominator,
            a._denominator * b._denominator);
    }

    /// <summary>
    /// Вычитает одну дробь из другой.
    /// </summary>
    public static Fraction operator -(Fraction a, Fraction b)
    {
        return new Fraction(
            a._numerator * b._denominator
            - b._numerator * a._denominator,
            a._denominator * b._denominator);
    }

    /// <summary>
    /// Умножает две дроби.
    /// </summary>
    public static Fraction operator *(Fraction a, Fraction b)
    {
        return new Fraction(
            a._numerator * b._numerator,
            a._denominator * b._denominator);
    }

    /// <summary>
    /// Делит одну дробь на другую.
    /// </summary>
    public static Fraction operator /(Fraction a, Fraction b)
    {
        return new Fraction(
            a._numerator * b._denominator,
            a._denominator * b._numerator);
    }

    /// <summary>
    /// Складывает дробь и целое число.
    /// </summary>
    public static Fraction operator +(Fraction a, int b)
    {
        return a + new Fraction(b, 1);
    }

    /// <summary>
    /// Вычитает целое число из дроби.
    /// </summary>
    public static Fraction operator -(Fraction a, int b)
    {
        return a - new Fraction(b, 1);
    }

    /// <summary>
    /// Умножает дробь на целое число.
    /// </summary>
    public static Fraction operator *(Fraction a, int b)
    {
        return a * new Fraction(b, 1);
    }

    /// <summary>
    /// Делит дробь на целое число.
    /// </summary>
    public static Fraction operator /(Fraction a, int b)
    {
        return a / new Fraction(b, 1);
    }

    /// <summary>
    /// Складывает целое число и дробь.
    /// </summary>
    public static Fraction operator +(int a, Fraction b)
    {
        return new Fraction(a, 1) + b;
    }

    /// <summary>
    /// Вычитает дробь из целого числа.
    /// </summary>
    public static Fraction operator -(int a, Fraction b)
    {
        return new Fraction(a, 1) - b;
    }

    /// <summary>
    /// Умножает целое число на дробь.
    /// </summary>
    public static Fraction operator *(int a, Fraction b)
    {
        return new Fraction(a, 1) * b;
    }

    /// <summary>
    /// Делит целое число на дробь.
    /// </summary>
    public static Fraction operator /(int a, Fraction b)
    {
        return new Fraction(a, 1) / b;
    }
}

/// <summary>
/// Дробь с кэшированием вещественного значения.
/// </summary>
public class CachedFraction : Fraction
{
    private double _cachedValue;
    private bool _isCached;

    /// <summary>
    /// Создает дробь с кэшем.
    /// </summary>
    public CachedFraction(int numerator, int denominator)
        : base(numerator, denominator)
    {
        _isCached = false;
    }

    /// <summary>
    /// Возвращает сохраненное или вычисленное значение.
    /// </summary>
    public override double GetValue()
    {
        if (!_isCached)
        {
            _cachedValue = base.GetValue();
            _isCached = true;
        }

        return _cachedValue;
    }

    /// <summary>
    /// Изменяет числитель и сбрасывает кэш.
    /// </summary>
    public override void SetNumerator(int value)
    {
        base.SetNumerator(value);
        _isCached = false;
    }

    /// <summary>
    /// Изменяет знаменатель и сбрасывает кэш.
    /// </summary>
    public override void SetDenominator(int value)
    {
        base.SetDenominator(value);
        _isCached = false;
    }
}