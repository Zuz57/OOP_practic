using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

// =====================================================================
//  Проект «Калькулятор дробей»
//  Класс Fraction + консольное меню.
//  Реализованы задачи 1–10 технического задания и все 15
//  дополнительных задач (ввод, меню, проверки, история, перегрузка
//  операторов и т.д.).
// =====================================================================

/// <summary>
/// Обыкновенная дробь вида numerator/denominator.
/// </summary>
class Fraction : IComparable<Fraction>
{
    // ---------- Задача 1. Поля класса ----------
    private int numerator;    // числитель
    private int denominator;  // знаменатель

    public int Numerator => numerator;
    public int Denominator => denominator;

    // ---------- Задача 2. Конструктор с проверкой ----------
    public Fraction(int numerator, int denominator)
    {
        if (denominator == 0)
            throw new ArgumentException("Знаменатель не может быть равен нулю!");

        this.numerator = numerator;
        this.denominator = denominator;

        // Знак всегда храним в числителе: 1/-2 -> -1/2
        // (саму дробь не сокращаем, чтобы метод Simplify() имел смысл: 10/20 -> 1/2)
        if (this.denominator < 0)
        {
            this.numerator = -this.numerator;
            this.denominator = -this.denominator;
        }
    }

    /// <summary>
    /// Создаёт сокращённую дробь из промежуточных значений типа long
    /// (защита от переполнения при умножении int на int).
    /// </summary>
    private static Fraction Create(long num, long den)
    {
        if (den == 0)
            throw new DivideByZeroException("Делить на ноль нельзя!");

        long gcd = GCD(num, den);
        if (gcd != 0)
        {
            num /= gcd;
            den /= gcd;
        }
        if (den < 0)
        {
            num = -num;
            den = -den;
        }

        if (num > int.MaxValue || num < int.MinValue || den > int.MaxValue)
            throw new OverflowException("Результат слишком большой для хранения в дроби.");

        return new Fraction((int)num, (int)den);
    }

    // Наибольший общий делитель (алгоритм Евклида)
    private static long GCD(long a, long b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);
        while (b != 0)
        {
            long temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }

    // ---------- Задача 3. Вывод дроби ----------
    public override string ToString()
    {
        return $"{numerator}/{denominator}";
    }

    public void Display()
    {
        Console.WriteLine(ToString());
    }

    // ---------- Задача 4. Сложение ----------
    public Fraction Add(Fraction other)
    {
        return Create(
            (long)numerator * other.denominator + (long)other.numerator * denominator,
            (long)denominator * other.denominator);
    }

    // ---------- Задача 5. Вычитание ----------
    public Fraction Subtract(Fraction other)
    {
        return Create(
            (long)numerator * other.denominator - (long)other.numerator * denominator,
            (long)denominator * other.denominator);
    }

    // ---------- Задача 6. Умножение ----------
    public Fraction Multiply(Fraction other)
    {
        return Create(
            (long)numerator * other.numerator,
            (long)denominator * other.denominator);
    }

    // ---------- Задача 7. Деление (с проверкой деления на ноль) ----------
    public Fraction Divide(Fraction other)
    {
        if (other.numerator == 0)
            throw new DivideByZeroException("Делить на ноль нельзя!");

        return Create(
            (long)numerator * other.denominator,
            (long)denominator * other.numerator);
    }

    // ---------- Задача 8. Сокращение ----------
    /// <summary>Сокращает текущую дробь до несократимого вида и возвращает её же.</summary>
    public Fraction Simplify()
    {
        int gcd = (int)GCD(numerator, denominator);
        if (gcd != 0)
        {
            numerator /= gcd;
            denominator /= gcd;
        }
        return this;
    }

    /// <summary>Возвращает сокращённую копию, не изменяя исходную дробь.</summary>
    public Fraction GetSimplified()
    {
        return new Fraction(numerator, denominator).Simplify();
    }

    // ---------- Задача 9. Сравнение ----------
    /// <summary>
    /// Возвращает 1, если текущая дробь больше, -1 — если меньше, 0 — если равны.
    /// </summary>
    public int Compare(Fraction other)
    {
        long left = (long)numerator * other.denominator;
        long right = (long)other.numerator * denominator;
        return left.CompareTo(right);
    }

    public int CompareTo(Fraction other)
    {
        if (other is null) return 1;
        return Compare(other);
    }

    // ---------- Задача 10. Смешанное число ----------
    public string ToMixedNumber()
    {
        Fraction f = GetSimplified();
        int whole = f.numerator / f.denominator;
        int remainder = Math.Abs(f.numerator % f.denominator);

        if (remainder == 0)
            return whole.ToString();

        if (whole == 0)
            return f.ToString();

        return $"{whole} {remainder}/{f.denominator}";
    }

    // ---------- Доп. задача 6. Десятичная дробь ----------
    public double ToDecimal()
    {
        return (double)numerator / denominator;
    }

    public string ToDecimalString()
    {
        return ToDecimal().ToString("0.######", CultureInfo.InvariantCulture);
    }

    // ---------- Доп. задача 7. Возведение в степень ----------
    public Fraction Power(int exponent)
    {
        if (exponent == 0)
            return new Fraction(1, 1);

        Fraction baseFraction = this;
        if (exponent < 0)
        {
            baseFraction = Reciprocal();   // a^(-n) = (1/a)^n
        }

        long exp = Math.Abs((long)exponent);
        long num = checked(PowLong(baseFraction.numerator, exp));
        long den = checked(PowLong(baseFraction.denominator, exp));
        return Create(num, den);
    }

    // Быстрое возведение в степень с контролем переполнения
    private static long PowLong(long value, long exp)
    {
        long result = 1;
        while (exp > 0)
        {
            if ((exp & 1) == 1)
                result = checked(result * value);
            exp >>= 1;
            if (exp > 0)
                value = checked(value * value);
        }
        return result;
    }

    // ---------- Доп. задача 8. Обратная дробь ----------
    public Fraction Reciprocal()
    {
        if (numerator == 0)
            throw new DivideByZeroException("У нулевой дроби нет обратной!");

        return new Fraction(denominator, numerator);
    }

    // ---------- Доп. задача 9. Правильная / неправильная дробь ----------
    /// <summary>Правильная дробь: |числитель| меньше знаменателя.</summary>
    public bool IsProper()
    {
        return Math.Abs((long)numerator) < denominator;
    }

    // ---------- Доп. задачи 11–14. Перегрузка + - * / ----------
    public static Fraction operator +(Fraction a, Fraction b) => a.Add(b);
    public static Fraction operator -(Fraction a, Fraction b) => a.Subtract(b);
    public static Fraction operator *(Fraction a, Fraction b) => a.Multiply(b);
    public static Fraction operator /(Fraction a, Fraction b) => a.Divide(b);

    // Сравнение через операторы (удобно в дополнение к Compare)
    public static bool operator >(Fraction a, Fraction b) => a.Compare(b) > 0;
    public static bool operator <(Fraction a, Fraction b) => a.Compare(b) < 0;
    public static bool operator >=(Fraction a, Fraction b) => a.Compare(b) >= 0;
    public static bool operator <=(Fraction a, Fraction b) => a.Compare(b) <= 0;

    // ---------- Доп. задача 15. Перегрузка == и != ----------
    // Дроби равны по значению: 1/2 == 2/4
    public static bool operator ==(Fraction a, Fraction b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.Compare(b) == 0;
    }

    public static bool operator !=(Fraction a, Fraction b) => !(a == b);

    public override bool Equals(object obj)
    {
        return obj is Fraction other && this == other;
    }

    public override int GetHashCode()
    {
        Fraction f = GetSimplified();
        return HashCode.Combine(f.numerator, f.denominator);
    }
}

/// <summary>
/// Консольное приложение с меню.
/// </summary>
class Program
{
    // Доп. задача 10. История вычислений
    private static readonly List<string> history = new List<string>();

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        try { Console.InputEncoding = Encoding.UTF8; } catch { /* в некоторых консолях недоступно */ }

        bool running = true;
        while (running)   // Доп. задача 4. Повторное вычисление
        {
            PrintHeader();

            // Доп. задачи 1, 2, 5. Ввод с клавиатуры с проверкой
            Console.WriteLine("Введите первую дробь:");
            Fraction f1 = ReadFraction();
            Console.WriteLine();
            Console.WriteLine("Введите вторую дробь:");
            Fraction f2 = ReadFraction();
            Console.WriteLine();

            // Доп. задача 3. Меню выбора операции
            PrintMenu();
            int choice = ReadInt("Ваш выбор: ", 0, 11);
            Console.WriteLine();

            if (choice == 0)
            {
                break;
            }

            try
            {
                Console.WriteLine("Результат:");
                ExecuteOperation(choice, f1, f2);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
            catch (OverflowException ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }

            Console.WriteLine();
            running = AskContinue();
            Console.WriteLine();
        }

        Console.WriteLine("Работа программы завершена. До свидания!");
    }

    static void PrintHeader()
    {
        Console.WriteLine("================================");
        Console.WriteLine("       КАЛЬКУЛЯТОР ДРОБЕЙ");
        Console.WriteLine("================================");
    }

    static void PrintMenu()
    {
        Console.WriteLine("Выберите операцию:");
        Console.WriteLine("1. Сложение");
        Console.WriteLine("2. Вычитание");
        Console.WriteLine("3. Умножение");
        Console.WriteLine("4. Деление");
        Console.WriteLine("5. Сравнение");
        Console.WriteLine("6. Сокращение");
        Console.WriteLine("7. Возведение в степень (первая дробь)");
        Console.WriteLine("8. Обратная дробь");
        Console.WriteLine("9. Проверка: правильная / неправильная");
        Console.WriteLine("10. Смешанное число");
        Console.WriteLine("11. История вычислений");
        Console.WriteLine("0. Выход");
    }

    static void ExecuteOperation(int choice, Fraction f1, Fraction f2)
    {
        switch (choice)
        {
            case 1:
                ShowBinary(f1, "+", f2, f1 + f2);
                break;

            case 2:
                ShowBinary(f1, "-", f2, f1 - f2);
                break;

            case 3:
                ShowBinary(f1, "×", f2, f1 * f2);
                break;

            case 4:
                ShowBinary(f1, "÷", f2, f1 / f2);
                break;

            case 5:
            {
                int cmp = f1.Compare(f2);
                string sign = cmp > 0 ? ">" : cmp < 0 ? "<" : "=";
                string line = $"{f1} {sign} {f2}";
                Console.WriteLine(line);
                Console.WriteLine($"Проверка оператором ==: {f1} == {f2} -> {(f1 == f2 ? "Да" : "Нет")}");
                Console.WriteLine($"Проверка оператором !=: {f1} != {f2} -> {(f1 != f2 ? "Да" : "Нет")}");
                AddToHistory(line);
                break;
            }

            case 6:
                ShowUnary(f1, "сокращение", f1.GetSimplified().ToString());
                ShowUnary(f2, "сокращение", f2.GetSimplified().ToString());
                break;

            case 7:
            {
                int exponent = ReadInt("Введите показатель степени: ", -30, 30);
                Fraction result = f1.Power(exponent);
                string line = $"({f1})^{exponent} = {result}";
                Console.WriteLine(line + $"   (десятичная: {result.ToDecimalString()})");
                AddToHistory(line);
                break;
            }

            case 8:
                ShowReciprocal(f1);
                ShowReciprocal(f2);
                break;

            case 9:
                ShowUnary(f1, "тип", f1.IsProper() ? "правильная дробь" : "неправильная дробь");
                ShowUnary(f2, "тип", f2.IsProper() ? "правильная дробь" : "неправильная дробь");
                break;

            case 10:
                ShowUnary(f1, "смешанное число", f1.ToMixedNumber());
                ShowUnary(f2, "смешанное число", f2.ToMixedNumber());
                break;

            case 11:
                PrintHistory();
                break;
        }
    }

    static void ShowBinary(Fraction a, string op, Fraction b, Fraction result)
    {
        string line = $"{a} {op} {b} = {result}";
        Console.WriteLine(line);
        if (!result.IsProper())
            Console.WriteLine($"Смешанное число: {result.ToMixedNumber()}");
        Console.WriteLine($"Десятичная дробь: {result.ToDecimalString()}");
        AddToHistory(line);
    }

    static void ShowUnary(Fraction f, string operation, string result)
    {
        string line = $"{f} — {operation}: {result}";
        Console.WriteLine(line);
        AddToHistory(line);
    }

    static void ShowReciprocal(Fraction f)
    {
        try
        {
            ShowUnary(f, "обратная дробь", f.Reciprocal().ToString());
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"{f} — {ex.Message}");
        }
    }

    static void AddToHistory(string line)
    {
        history.Add($"[{DateTime.Now:HH:mm:ss}] {line}");
    }

    static void PrintHistory()
    {
        if (history.Count == 0)
        {
            Console.WriteLine("История пуста.");
            return;
        }

        Console.WriteLine("История вычислений:");
        for (int i = 0; i < history.Count; i++)
            Console.WriteLine($"{i + 1}. {history[i]}");
    }

    // ---------- Ввод данных с проверкой ----------

    static Fraction ReadFraction()
    {
        int num = ReadInt("Числитель: ", int.MinValue + 1, int.MaxValue);

        while (true)
        {
            int den = ReadInt("Знаменатель: ", int.MinValue + 1, int.MaxValue);
            try
            {
                return new Fraction(num, den);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message + " Повторите ввод.");
            }
        }
    }

    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (input == null)   // конец входного потока (Ctrl+Z / Ctrl+D)
            {
                Console.WriteLine();
                Console.WriteLine("Ввод прерван. Работа программы завершена.");
                Environment.Exit(0);
            }

            if (int.TryParse(input.Trim(), out int value) && value >= min && value <= max)
                return value;

            if (min > int.MinValue + 1 || max < int.MaxValue)
                Console.WriteLine($"Ошибка: введите целое число от {min} до {max}.");
            else
                Console.WriteLine("Ошибка: введите целое число.");
        }
    }

    static bool AskContinue()
    {
        while (true)
        {
            Console.Write("Продолжить работу? Да / Нет: ");
            string input = Console.ReadLine();
            if (input == null) return false;

            string answer = input.Trim().ToLowerInvariant();
            if (answer == "да" || answer == "д" || answer == "yes" || answer == "y")
                return true;
            if (answer == "нет" || answer == "н" || answer == "no" || answer == "n")
                return false;

            Console.WriteLine("Пожалуйста, введите «Да» или «Нет».");
        }
    }
}
