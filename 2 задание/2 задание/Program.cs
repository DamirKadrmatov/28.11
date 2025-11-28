using System;
using System.Collections.Generic;

namespace TruthTable
{
    public class TruthTableBuilder
    {
        public static void BuildTruthTable(string expression)
        {
            // Простое выражение с двумя переменными
            Console.WriteLine($"Таблица истинности для выражения: {expression}");
            Console.WriteLine("A\tB\tResult");

            bool[] values = { false, true };

            foreach (bool a in values)
            {
                foreach (bool b in values)
                {
                    bool result = EvaluateExpression(expression, a, b);
                    Console.WriteLine($"{a}\t{b}\t{result}");
                }
            }
        }

        private static bool EvaluateExpression(string expression, bool a, bool b)
        {
            // Простая реализация для выражений типа "A AND B", "A OR B", "NOT A"
            expression = expression.ToUpper().Replace(" ", "");

            if (expression == "AANDB" || expression == "A&&B")
                return a && b;
            else if (expression == "AORB" || expression == "A||B")
                return a || b;
            else if (expression == "NOTA" || expression == "!A")
                return !a;
            else if (expression == "A→B" || expression == "A->B")
                return !a || b;
            else
                return false; // По умолчанию
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Построение таблиц истинности");

            string[] expressions = { "A AND B", "A OR B", "NOT A", "A → B" };

            foreach (string expr in expressions)
            {
                TruthTableBuilder.BuildTruthTable(expr);
                Console.WriteLine();
            }
        }
    }
}
  
    

