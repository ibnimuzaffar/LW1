using UserInterface;
using MathMethods;
using System.ComponentModel;

namespace LW1_Program;


class Program
{
    static void Main(string[] args)
    {
        const string info = """
            Программа создана для лабораторной работы №1 варианта №2 РПС
            Программа создана для приближенного получения корней квадратного уравнения ax^2 + bx + c = 0
            c помощью метода Ньютона на заданном интервале и заданных значениях a, b, c.
            Результатом программы являются корни или корень квадратного уравнения или сообщение об отсутствии
            вещественных корней на заданном интервале.
            Автор: студент группы 443 Акпаров Шукрулло
            """;

        Menu menu = new Menu(0, 7);

        (double a, double b, double c) coefs = (0, 0, 0);
        (double begin, double end) interval = (0, 0);
        (double?, double?) roots = (0, 0);

        QuardaticEquation qe;

        while (true)
        {
            Console.Write(info + "\n");

            switch (menu.PrintAndGetChoice())
            {
                case MenuItem.InputFromConsole:
                    while (true)
                    {
                        try
                        {
                            coefs = IOHandler.GetCoefficients();
                            interval = IOHandler.GetInterval();

                            qe = new QuardaticEquation(coefs.a, coefs.b, coefs.c);
                            roots = NewtonMethod.FindRoots(qe, interval.begin, interval.end);

                            IOHandler.PrintEquationAndRoots(qe.ToString(), interval.begin, interval.end, roots);

                            menu.IsDataLoaded = true;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }

                        if (!IOHandler.CheckForEnterKey()) continue;

                        break;
                    }

                    break;
                case MenuItem.LoadFromFile:
                    while (true)
                    {
                        try
                        {
                            string fileName = IOHandler.GetFileNameForInput();

                            (coefs, interval) = IOHandler.ReadCoefsAndInterval(fileName);

                            qe = new QuardaticEquation(coefs.a, coefs.b, coefs.c);
                            roots = NewtonMethod.FindRoots(qe, interval.begin, interval.end);

                            IOHandler.PrintEquationAndRoots(qe.ToString(), interval.begin, interval.end, roots);

                            menu.IsDataLoaded = true;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }

                        if (!IOHandler.CheckForEnterKey()) continue;

                        break;

                    }
                    break;
                case MenuItem.SaveInputToFile:
                    while (true)
                    {
                        try
                        {
                            string fileName = IOHandler.GetFileNameForOutput();

                            IOHandler.WriteCoefsAndInterval(fileName, coefs, interval);

                            IOHandler.PrintFullPath(fileName);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }

                        if (!IOHandler.CheckForEnterKey()) continue;

                        break;
                    }
                    break;
                case MenuItem.SaveResultToFile:
                    while (true)
                    {
                        try
                        {
                            string fileName = IOHandler.GetFileNameForOutput();

                            IOHandler.WriteRootsAndCoefsAndInterval(fileName, roots, coefs, interval);

                            IOHandler.PrintFullPath(fileName);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }

                        if (!IOHandler.CheckForEnterKey()) continue;

                        break;

                    }
                    break;
                case MenuItem.Exit:
                    return;
            }

            Console.Clear();
        }
    }
        
}