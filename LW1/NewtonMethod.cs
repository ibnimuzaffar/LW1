using MathMethods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathMethods;

// класс, который ищет корень квадратного уравнения с помощью метода Ньютона
public static class NewtonMethod
{
    // точность вычислений
    private const double precision = 0.0001;

    // возвращает найденные корни квадратного уравнения в интервале (begin, end)
    // если в интервале корень один возвращается кортеж, где первый элемент - корень, второй - null
    // если корней нет или их нет в интервале возвращает (null, null)
    public static (double?, double?) FindRoots(QuardaticEquation qe, double begin, double end)
    {
        double discr = qe.GetDiscriminant();
        if (discr < 0) return (null, null);

        // поиск корня с начала
        double currentGuess = begin;

        while (Math.Abs(qe.GetValueAt(currentGuess) / (2 * qe.A * currentGuess + qe.B)) >= precision)
        {
            currentGuess = currentGuess - (qe.GetValueAt(currentGuess) / (2 * qe.A * currentGuess + qe.B));
        }

        double root1 = currentGuess;

        // поиск корня с конца
        currentGuess = end;

        while (Math.Abs(qe.GetValueAt(currentGuess) / (2 * qe.A * currentGuess + qe.B)) >= precision)
        {
            currentGuess = currentGuess - (qe.GetValueAt(currentGuess) / (2 * qe.A * currentGuess + qe.B));
        }
        double root2 = currentGuess;

        root1 = Math.Round(root1, 3);
        root2 = Math.Round(root2, 3);

        // проверка корней на попадание в интервал
        if ((root1 >= end || root1 <= begin) && (root2 > begin && root2 < end))
        {
            return (root2, null);
        }
        else if ((root1 > begin && root1 < end) && (root2 >= end || root2 <= begin))
        {
            return (root1, null);
        }
        else if ((root1 >= end || root1 <= begin) && (root2 >= end || root2 <= begin))
        {
            return (null, null);
        }
        else
        {
            if (root1 == root2)
            {
                return (root1, null);
            }
            else
            {
                return (root1, root2);
            }
        }
    }
}

