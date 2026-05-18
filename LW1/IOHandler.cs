using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserInterface;
public static class IOHandler
{
    // спрашивает у пользователя коэффциеинты квадратного уравнения
    public static (double, double, double) GetCoefficients()
    {
        double a, b, c;
        
        try
        {
            Console.Write("Введите коэффициент a: ");
            a = GetDouble();
            if (a == 0) throw new Exception("Некорректный коэфициент а");

            Console.Write("Введите коэффициент b: ");
            b = GetDouble();

            Console.Write("Введите коэффициент c: ");
            c = GetDouble();
        }
        catch (FormatException)
        {
            throw new Exception("Некорректный ввод");
        }
        catch (OverflowException)
        {
            throw new Exception("Введенное число не вмещается в тип double");
        }
        
        return (a, b, c);
    }

    // спрашивает у пользователя интервал
    public static (double, double) GetInterval()
    {
        double begin, end;

        try
        {
            Console.Write("Введите начало интервала: ");
            begin = GetDouble();

            Console.Write("Введите конец интервала: ");
            end = GetDouble();

            if (end <= begin) throw new Exception("Некорректный конец интервала");
        }
        catch (FormatException)
        {
            throw new Exception("Некорректный ввод");
        }
        catch (OverflowException)
        {
            throw new Exception("Введенное число не вмещается в тип double");
        }
        
        return (begin, end);
    }

    // выводит на консоль уравнение и корни
    public static void PrintEquationAndRoots(string qe, double begin, double end,(double?, double?) roots)
    {
        if (roots == (null, null))
        {
            Console.WriteLine($"Уравнение {qe} не имеет вещественных корней в интервале ({begin}; {end})");
        }
        else if (roots.Item1 != null && roots.Item2 != null)
        {
            // заменяем -0 на 0
            if (roots.Item1 == Double.NegativeZero) roots.Item1 = 0.0;
            if (roots.Item2 == Double.NegativeZero) roots.Item2 = 0.0;

            Console.WriteLine($"Уравнение {qe} имеет корни: {roots.Item1}, {roots.Item2} в интервале ({begin}, {end})");
        }
        else
        {
            // заменяем -0 на 0
            if (roots.Item1 == Double.NegativeZero) roots.Item1 = 0.0;
            Console.WriteLine($"Уравнение {qe} имеет корень {roots.Item1} в интервале ({begin}, {end})");
        }
        
    }

    // Спрашивает у пользователя файл, чтобы загрузить данные в программу
    public static string GetFileNameForInput()
    {
        string? fileName;
        
        Console.Write("Введите название файла: ");
        fileName = GetLine();

        if (!File.Exists(fileName)) throw new Exception("Такого файла не существует");

        return fileName;
        
    }

    // спрашивает у пользователя файл, чтобы загрузить в него исходные данные
    public static string GetFileNameForOutput()
    {
        string? fileName;

        Console.Write("Введите название файла: ");
        fileName = GetLine();

        if (!FileUtils.IsPathValid(fileName)) throw new Exception("Путь к файлу содердит недопустимые символы");
        if (!FileUtils.IsFileNameValid(Path.GetFileName(fileName))) throw new Exception("Название файла содержит недопустимые символы");

        if (File.Exists(fileName))
        {
            if (YesOrNo("Указанный файл уже существует. Добавить данные в файл? (да/нет) "))
            {
                if (FileUtils.IsFileReadOnly(fileName)) throw new Exception("Указанный файл доступен только для чтения");
                if (FileUtils.IsFileDirectory(fileName)) throw new Exception("По указанному пути находится папка, а не файл");
                return fileName;
            }
            else
            {
                throw new Exception("");
            }
            
        }
        else
        {
            return fileName;
        }
    }

    // считывает с указанного файла коэффициенты и интервал
    public static ((double, double, double), (double, double)) ReadCoefsAndInterval(string fileName)
    {
        (double a, double b, double c) coefs = (0, 0, 0);
        (double begin, double end) interval = (0, 0);

        try
        {
            string line = FileUtils.ReadLastLine(fileName);

            char[] separators = new char[] { ' ', '=' };

            string[] splitted = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            if (splitted.Length < 8 ||
                !splitted.Contains("a") ||
                !splitted.Contains("b") ||
                !splitted.Contains("c") ||
                !splitted.Contains("d") || 
                !splitted.Contains("e"))
            {
                throw new Exception("Недостаточно данных");
            }

            // получаем число, следующее после "a"
            double a = Double.Parse(splitted[(Array.FindIndex(splitted, (part) => part == "a")) + 1]);

            // получаем число, следующее после "b"
            double b = Double.Parse(splitted[(Array.FindIndex(splitted, (part) => part == "b")) + 1]);

            // получаем число, следующее после "c"
            double c = Double.Parse(splitted[(Array.FindIndex(splitted, (part) => part == "c")) + 1]);

            // получаем число, следующее после "d"
            double begin = Double.Parse(splitted[(Array.FindIndex(splitted, (part) => part == "d")) + 1]);

            // получаем число, следующее после "e"
            double end = Double.Parse(splitted[(Array.FindIndex(splitted, (part) => part == "e")) + 1]);

            if (a == 0) throw new Exception("Коэффициент а не может быть равным 0");

            if (begin >= end) throw new Exception("Некорректный интервал");

            coefs = (a, b, c);
            interval = (begin, end);
        }
        catch (FormatException)
        {
            throw new Exception("Некорректные данные");
        }

        return (coefs, interval);
    }

    // записывает в указанный файл коэффцициенты и интервал
    public static void WriteCoefsAndInterval(
        string fileName, 
        (double a, double b, double c) coefs, 
        (double begin, double end) interval)
    {
        File.AppendAllText(fileName, $"\na = {coefs.a} b = {coefs.b} c = {coefs.c} d = {interval.begin} e = {interval.end}");
    }

    // записывает в указанный файл корни, коэффициенты и интервал
    public static void WriteRootsAndCoefsAndInterval(
        string fileName,
        (double?, double?) roots,
        (double a, double b, double c) coefs,
        (double begin, double end) interval)
    {
        string text = $"\na = {coefs.a} b = {coefs.b} c = {coefs.c} d = {interval.begin} e = {interval.end} ";

        if (roots.Item1 == null && roots.Item2 == null)
        {
            text += "корней нет";
        }
        else if (roots.Item1 != null && roots.Item2 == null)
        {
            text += $"один корень x = {roots.Item1}";
        }
        else
        {
            text += $"два корня x1 = {roots.Item1} x2 = {roots.Item2}";
        }


        File.AppendAllText(fileName, text);
    }

    // выводит полный путь к файлу в консоль
    public static void PrintFullPath(string fileName)
    {
        Console.WriteLine("Файл был сохранен по адресу: " + Path.GetFullPath(fileName));
    }

    // считывает непустую строку с консоли
    private static string GetLine()
    {
        while (true)
        {
            string? input = Console.ReadLine();
            if (input != "" && input != null) return input;
        }
    }

    // считывает число с плавающей точкой с консоли
    private static double GetDouble()
    {
        while (true)
        {
            string? input = Console.ReadLine();
            if (input != "" && input != null) return Double.Parse(input);
        }        
    }

    // спрашивает пользователя, возвращает true или false, в зависимости от ответа
    private static bool YesOrNo(string message)
    {
        string? response;
        while (true)
        {
            Console.Write(message);
            response = GetLine();

            if (response.ToLower() == "да") return true;
            if (response.ToLower() == "нет") return false;

            Console.WriteLine("Некорректный ответ");
        }
    }

    // возвращает true, если была нажата клавиша Enter, в противном случае возваращает false
    public static bool CheckForEnterKey()
    {
        Console.WriteLine("Нажмите Enter для выхода в меню или любую другую клавишу, чтобы повторить ввод.");

        // Считываем нажатую клавишу, не отображая её в консоли
        ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);

        // Проверяем, была ли нажата клавиша Enter
        return keyInfo.Key == ConsoleKey.Enter;
    }
}

