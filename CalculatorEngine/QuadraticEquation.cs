using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    public class QuadraticEquation
    {
        public double a { get; set; }
        public double b { get; set; }
        public double c { get; set; }

        public string Solve()
        {
            double discriminat = b * b - 4 * a * c;
            double x1, x2;

            if (a == 0)
            {
                if (b != 0)
                {
                    x1 = -c / b;
                    return "Один корень x1 = " + x1;
                }
                else if (c != 0)
                {
                    return "Решений " + c + " = 0 нет";
                }
                else
                {
                    return "Введите коэффциенты";
                }
            } else if (discriminat == 0)
            {
                x1 = -b / 2 / a;
                return "x1 = x2 = " + x1;
            } else if (discriminat < 0)
            {
                return "Нет вещественных корней";
            } else
            {
                x1 = (-b + Math.Sqrt(discriminat)) / 2 / a;
                x2 = (-b - Math.Sqrt(discriminat)) / 2 / a;
                return "x1 = " + x1 + ", x2 = " + x2;
            }
        }
    }
}
