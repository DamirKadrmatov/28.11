using System;

namespace LogicalExpressionChecker
{
    public class ExpressionChecker
    {
        public static void CheckExpression(string expression)
        {
            bool isTautology = true;
            bool isContradiction = true;
            bool isSatisfiable = false;

            bool[] values = { false, true };

            foreach (bool a in values)
            {
                foreach (bool b in values)
                {
                    bool result = Evaluate(expression, a, b);

                    if (result)
                        isContradiction = false;
                    else
                        isTautology = false;

                    if (result)
                        isSatisfiable = true;
                }
            }

            Console.WriteLine($"Выражение: {expression}");
            Console.WriteLine($"Тавтология: {isTautology}");
            Console.WriteLine($"Противоречие: {isContradiction}");
            Console.WriteLine($"Выполнимое: {isSatisfiable}");
            Console.WriteLine();
        }

        private static bool Evaluate(string expression, bool a, bool b)
        {
            expression = expression.ToUpper().Replace(" ", "");

            if (expression == "AANDB")
                return a && b;
            else if (expression == "AORB")
                return a || b;
            else if (expression == "A→B")
                return !a || b;
            else if (expression == "AANDB")
                return a && b;
            else
                return false;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Проверка логических выражений");

            ExpressionChecker.CheckExpression("A AND B");
            ExpressionChecker.CheckExpression("A OR B");
            ExpressionChecker.CheckExpression("A AND NOT A"); 
            ExpressionChecker.CheckExpression("A OR NOT A"); 
        }
    }
}