using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MathMethods;

// класс представляет квадратное уравнение, хранит его коэффициенты, а так же содержит методы для нахождения дискриминента и корней
public class QuardaticEquation
{
    private const int fractionalDigitsNumber = 3;

    // коэффициенты квадратного уравнения
    public double A { get; }
    public double B { get; }
    public double C { get; }

    public QuardaticEquation(double a, double b, double c)
    {
        A = a;
        B = b;
        C = c;
    }

    // возвращает значение функции f(x)=a*x^2 + bx + c в точке x
    public double GetValueAt(double x)
    {
        return A * x * x + B * x + C;
    }

    // возвращает значение дискриминанта
    public double GetDiscriminant()
    {
        return B * B - 4 * A * C;
    }

    // возвращает корни квадратного уравнения
    // используется для тестирования
    public (double?, double?) FindRoots()
    {
        if (this.GetDiscriminant() < 0)
        {
            return (null, null);
        }
        else if (this.GetDiscriminant() > 0)
        {
            double root1 = (-B - Math.Sqrt(B * B - 4 * A * C)) / (2 * A);
            double root2 = (-B + Math.Sqrt(B * B - 4 * A * C)) / (2 * A);

            root1 = Math.Round(root1, 3);
            root2 = Math.Round(root2, 3);

            return (root1, root2);
        }
        else
        {
            double root = Math.Round((-B / (2 * A)), 3);
            return (root, null);
        }
        

        
    }

    override public string ToString()
    {
        double roundedA = Math.Round(this.A, fractionalDigitsNumber);
        double roundedB = Math.Round(this.B, fractionalDigitsNumber);
        double roundedC = Math.Round(this.C, fractionalDigitsNumber);

        return $"({roundedA})x^2 + ({roundedB})x + ({roundedC})";
    }
}

