using System;
using NCalc;

namespace MathMethodsApp
{
    public static class ExpressionParser
    {
        public static double Evaluate(string expr, double x)
        {
            // Подставляем значение x
            var e = new Expression(expr);
            e.Parameters["x"] = x;

            // Разрешаем стандартные функции: sin, cos, tan, exp, log, sqrt, pow
            e.EvaluateFunction += (name, args) =>
            {
                if (name == "sin") args.Result = Math.Sin(Convert.ToDouble(args.Parameters[0].Evaluate()));
                else if (name == "cos") args.Result = Math.Cos(Convert.ToDouble(args.Parameters[0].Evaluate()));
                else if (name == "tan") args.Result = Math.Tan(Convert.ToDouble(args.Parameters[0].Evaluate()));
                else if (name == "exp") args.Result = Math.Exp(Convert.ToDouble(args.Parameters[0].Evaluate()));
                else if (name == "log") args.Result = Math.Log(Convert.ToDouble(args.Parameters[0].Evaluate()));
                else if (name == "sqrt") args.Result = Math.Sqrt(Convert.ToDouble(args.Parameters[0].Evaluate()));
                else if (name == "pow") args.Result = Math.Pow(
                    Convert.ToDouble(args.Parameters[0].Evaluate()),
                    Convert.ToDouble(args.Parameters[1].Evaluate())
                );
            };

            var result = e.Evaluate();
            return Convert.ToDouble(result);
        }
    }
}
