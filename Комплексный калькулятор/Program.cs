// =====================================================================
//  Проект: «Комплексный калькулятор — Complex Calculator»
//  Язык:   C# (.NET), консольное приложение
// =====================================================================

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

// ---------------------------------------------------------------------
//  БЛОК 1. Класс и структура данных (задачи 1–6)
// ---------------------------------------------------------------------
class ComplexNumber                                     // Задача 1
{
    // Точность сравнения вещественных чисел
    private const double Epsilon = 1e-9;

    private double real;                                // Задача 2
    private double imaginary;                           // Задача 3

    // Задача 4: конструктор с двумя параметрами
    public ComplexNumber(double real, double imaginary)
    {
        this.real = real;
        this.imaginary = imaginary;
    }

    // Задача 5: свойства Real и Imaginary
    public double Real
    {
        get { return real; }
        set { real = value; }
    }

    public double Imaginary
    {
        get { return imaginary; }
        set { imaginary = value; }
    }

    // Задача 6: вывод комплексного числа на экран
    public void Display()
    {
        Console.WriteLine(ToString());
    }

    // -----------------------------------------------------------------
    //  БЛОК 2. Арифметические операции (задачи 7–12)
    // -----------------------------------------------------------------

    // Задача 7: (a+bi)+(c+di) = (a+c)+(b+d)i
    public ComplexNumber Add(ComplexNumber other)
    {
        return new ComplexNumber(real + other.real, imaginary + other.imaginary);
    }

    // Задача 8: (a+bi)-(c+di) = (a-c)+(b-d)i
    public ComplexNumber Subtract(ComplexNumber other)
    {
        return new ComplexNumber(real - other.real, imaginary - other.imaginary);
    }

    // Задача 9: (a+bi)(c+di) = (ac-bd)+(ad+bc)i
    public ComplexNumber Multiply(ComplexNumber other)
    {
        return new ComplexNumber(
            real * other.real - imaginary * other.imaginary,
            real * other.imaginary + imaginary * other.real);
    }

    // Задача 10: (a+bi)/(c+di) = ((ac+bd)+(bc-ad)i)/(c²+d²)
    public ComplexNumber Divide(ComplexNumber other)
    {
        // Задача 11: проверка деления на комплексный ноль
        if (other.IsZero())
            throw new DivideByZeroException("Деление на комплексный ноль (0 + 0i) невозможно!");

        double denominator = other.real * other.real + other.imaginary * other.imaginary;

        return new ComplexNumber(
            (real * other.real + imaginary * other.imaginary) / denominator,
            (imaginary * other.real - real * other.imaginary) / denominator);
    }

    // Задача 11 (вспомогательный метод): является ли число нулём
    public bool IsZero()
    {
        return Math.Abs(real) < Epsilon && Math.Abs(imaginary) < Epsilon;
    }

    // Задача 12: противоположное число  -z = -a - bi
    public ComplexNumber GetOpposite()
    {
        return new ComplexNumber(-real, -imaginary);
    }

    // -----------------------------------------------------------------
    //  БЛОК 3. Дополнительные математические операции (задачи 13–18)
    // -----------------------------------------------------------------

    // Задача 13: модуль |z| = √(a² + b²)
    public double GetModule()
    {
        return Math.Sqrt(real * real + imaginary * imaginary);
    }

    // Задача 14: аргумент arg(z) = atan2(b, a), в радианах (-π; π]
    public double GetArgument()
    {
        if (IsZero())
            throw new InvalidOperationException("Аргумент комплексного нуля не определён!");
        return Math.Atan2(imaginary, real);
    }

    // Задача 15: сопряжённое число  z̄ = a - bi
    public ComplexNumber GetConjugate()
    {
        return new ComplexNumber(real, -imaginary);
    }

    // Задача 16: квадрат  z² = (a² - b²) + 2abi
    public ComplexNumber Square()
    {
        return new ComplexNumber(real * real - imaginary * imaginary, 2 * real * imaginary);
    }

    // Задача 17: возведение в целую степень n (в т.ч. 0 и отрицательную)
    // Используется быстрое возведение в степень (бинарный алгоритм).
    public ComplexNumber Power(int n)
    {
        if (n == 0)
            return new ComplexNumber(1, 0);

        if (n < 0)
        {
            if (IsZero())
                throw new DivideByZeroException("Ноль нельзя возводить в отрицательную степень!");
            // z^(-n) = 1 / z^n
            return new ComplexNumber(1, 0).Divide(Power(-n));
        }

        ComplexNumber result = new ComplexNumber(1, 0);
        ComplexNumber baseValue = new ComplexNumber(real, imaginary);
        while (n > 0)
        {
            if ((n & 1) == 1)
                result = result.Multiply(baseValue);
            baseValue = baseValue.Square();
            n >>= 1;
        }
        return result;
    }

    // Задача 18: проверка равенства двух комплексных чисел (с точностью Epsilon)
    public bool IsEqual(ComplexNumber other)
    {
        if (other is null) return false;
        return Math.Abs(real - other.real) < Epsilon &&
               Math.Abs(imaginary - other.imaginary) < Epsilon;
    }

    // -----------------------------------------------------------------
    //  БЛОК 4. Перегрузка операторов (задачи 19–24)
    // -----------------------------------------------------------------
    public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b) => a.Add(b);       // 19
    public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b) => a.Subtract(b);  // 20
    public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b) => a.Multiply(b);  // 21
    public static ComplexNumber operator /(ComplexNumber a, ComplexNumber b) => a.Divide(b);    // 22

    // Унарный минус — дополнение к задаче 12
    public static ComplexNumber operator -(ComplexNumber a) => a.GetOpposite();

    // Задача 23
    public static bool operator ==(ComplexNumber a, ComplexNumber b)
    {
        if (a is null && b is null) return true;
        if (a is null || b is null) return false;
        return a.IsEqual(b);
    }

    // Задача 24
    public static bool operator !=(ComplexNumber a, ComplexNumber b) => !(a == b);

    // При перегрузке == и != нужно переопределить Equals и GetHashCode
    public override bool Equals(object obj) => obj is ComplexNumber other && IsEqual(other);

    public override int GetHashCode()
    {
        // Округляем, чтобы «почти равные» числа давали одинаковый хеш
        return HashCode.Combine(Math.Round(real, 9), Math.Round(imaginary, 9));
    }

    // Красивый вывод: 3 + 2i, 4 - 5i, -1.5 + 0i и т.д.
    public override string ToString()
    {
        double r = Clean(real);
        double im = Clean(imaginary);
        string sign = im >= 0 ? "+" : "-";
        return $"{Format(r)} {sign} {Format(Math.Abs(im))}i";
    }

    // Убираем «-0» и мелкий шум вычислений (например 1e-17)
    private static double Clean(double x) => Math.Abs(x) < Epsilon ? 0 : x;

    public static string Format(double x) =>
        Clean(x).ToString("0.######", CultureInfo.InvariantCulture);
}

// ---------------------------------------------------------------------
//  БЛОК 5. Пользовательский интерфейс (задачи 25–30)
// ---------------------------------------------------------------------
class Program
{
    // Задача 29: история выполненных операций
    static readonly List<string> history = new List<string>();

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        PrintHeader();

        ComplexNumber z1 = ReadComplex("Первое число");
        ComplexNumber z2 = ReadComplex("Второе число");

        // Задача 28: повторные вычисления — меню работает в цикле
        bool running = true;
        while (running)
        {
            PrintMenu(z1, z2);
            int choice = ReadInt("Ваш выбор: ", 0, 14);   // Задача 30: проверка ввода
            Console.WriteLine();

            try                                            // Задача 30: обработка ошибок
            {
                switch (choice)
                {
                    case 1:
                        Show($"({z1}) + ({z2})", (z1 + z2).ToString());
                        break;
                    case 2:
                        Show($"({z1}) - ({z2})", (z1 - z2).ToString());
                        break;
                    case 3:
                        Show($"({z1}) * ({z2})", (z1 * z2).ToString());
                        break;
                    case 4:
                        Show($"({z1}) / ({z2})", (z1 / z2).ToString());
                        break;
                    case 5:
                        Show($"|{z1}|", ComplexNumber.Format(z1.GetModule()));
                        Show($"|{z2}|", ComplexNumber.Format(z2.GetModule()));
                        break;
                    case 6:
                        ShowArgument(z1);
                        ShowArgument(z2);
                        break;
                    case 7:
                        Show($"conj({z1})", z1.GetConjugate().ToString());
                        Show($"conj({z2})", z2.GetConjugate().ToString());
                        break;
                    case 8:
                        Show($"-({z1})", (-z1).ToString());
                        Show($"-({z2})", (-z2).ToString());
                        break;
                    case 9:
                        Show($"({z1})^2", z1.Square().ToString());
                        Show($"({z2})^2", z2.Square().ToString());
                        break;
                    case 10:
                        {
                            int which = ReadInt("Какое число возвести в степень (1 или 2): ", 1, 2);
                            int n = ReadInt("Степень n (целое, от -100 до 100): ", -100, 100);
                            ComplexNumber z = which == 1 ? z1 : z2;
                            Show($"({z})^{n}", z.Power(n).ToString());
                            break;
                        }
                    case 11:
                        Show($"({z1}) == ({z2})", (z1 == z2) ? "true (числа равны)" : "false");
                        Show($"({z1}) != ({z2})", (z1 != z2) ? "true (числа не равны)" : "false");
                        break;
                    case 12:
                        z1 = ReadComplex("Первое число");
                        z2 = ReadComplex("Второе число");
                        Console.WriteLine("Числа обновлены.");
                        break;
                    case 13:
                        PrintHistory();
                        break;
                    case 14:
                        history.Clear();
                        Console.WriteLine("История очищена.");
                        break;
                    case 0:
                        running = false;
                        Console.WriteLine("До свидания!");
                        break;
                }
            }
            catch (DivideByZeroException ex)
            {
                PrintError(ex.Message);
                history.Add("ОШИБКА: " + ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                PrintError(ex.Message);
                history.Add("ОШИБКА: " + ex.Message);
            }
            catch (Exception ex)
            {
                PrintError("Непредвиденная ошибка: " + ex.Message);
            }

            if (running)
            {
                Console.WriteLine();
                Console.Write("Нажмите Enter, чтобы продолжить...");
                Console.ReadLine();
            }
        }
    }

    // ------------------------- Вывод --------------------------------

    static void PrintHeader()
    {
        Console.WriteLine("================================");
        Console.WriteLine("     КОМПЛЕКСНЫЙ КАЛЬКУЛЯТОР");
        Console.WriteLine("================================");
        Console.WriteLine();
    }

    static void PrintMenu(ComplexNumber z1, ComplexNumber z2)
    {
        Console.WriteLine();
        Console.WriteLine("--------------------------------");
        Console.Write("z1 = "); z1.Display();
        Console.Write("z2 = "); z2.Display();
        Console.WriteLine("--------------------------------");
        Console.WriteLine("ВЫБЕРИТЕ ОПЕРАЦИЮ:");
        Console.WriteLine();
        Console.WriteLine(" 1. Сложение");
        Console.WriteLine(" 2. Вычитание");
        Console.WriteLine(" 3. Умножение");
        Console.WriteLine(" 4. Деление");
        Console.WriteLine(" 5. Модуль");
        Console.WriteLine(" 6. Аргумент");
        Console.WriteLine(" 7. Сопряжённое число");
        Console.WriteLine(" 8. Противоположное число");
        Console.WriteLine(" 9. Квадрат числа");
        Console.WriteLine("10. Возведение в степень");
        Console.WriteLine("11. Сравнение чисел (== и !=)");
        Console.WriteLine("12. Ввести новые числа");
        Console.WriteLine("13. Показать историю операций");
        Console.WriteLine("14. Очистить историю");
        Console.WriteLine(" 0. Выход");
        Console.WriteLine();
    }

    // Выводит результат и сохраняет его в историю
    static void Show(string expression, string result)
    {
        Console.WriteLine("Результат:");
        Console.WriteLine(expression);
        Console.WriteLine("= " + result);
        Console.WriteLine();
        history.Add($"{expression} = {result}");
    }

    static void ShowArgument(ComplexNumber z)
    {
        double rad = z.GetArgument();
        double deg = rad * 180.0 / Math.PI;
        Show($"arg({z})",
             $"{ComplexNumber.Format(rad)} рад ({ComplexNumber.Format(deg)}°)");
    }

    static void PrintHistory()
    {
        Console.WriteLine("ИСТОРИЯ ОПЕРАЦИЙ:");
        if (history.Count == 0)
        {
            Console.WriteLine("(пусто)");
            return;
        }
        for (int i = 0; i < history.Count; i++)
            Console.WriteLine($"{i + 1}. {history[i]}");
    }

    static void PrintError(string message)
    {
        ConsoleColor old = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Ошибка: " + message);
        Console.ForegroundColor = old;
    }

    // ------------------------- Ввод ---------------------------------

    // Задачи 25 и 26: ввод действительной и мнимой частей
    static ComplexNumber ReadComplex(string title)
    {
        Console.WriteLine(title + ":");
        double re = ReadDouble("Real = ");
        double im = ReadDouble("Imaginary = ");
        Console.WriteLine();
        return new ComplexNumber(re, im);
    }

    // Задача 30: проверка корректности вещественного числа
    static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (input == null)                 // конец ввода (Ctrl+Z / Ctrl+D)
                Environment.Exit(0);

            input = input.Trim().Replace(',', '.');   // принимаем и 2,5 и 2.5

            if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                && !double.IsNaN(value) && !double.IsInfinity(value))
            {
                return value;
            }
            PrintError("введите число (например: 3, -2.5, 0,75).");
        }
    }

    // Задача 30: проверка корректности целого числа в диапазоне
    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (input == null)
                Environment.Exit(0);

            if (int.TryParse(input.Trim(), out int value) && value >= min && value <= max)
                return value;

            PrintError($"введите целое число от {min} до {max}.");
        }
    }
}
