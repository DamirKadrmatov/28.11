using System;

namespace LogicalOperations
{
    public class LogicOperations
    {
        // Логическое И (AND)
        public static bool AND(bool a, bool b) => a && b;

        // Логическое ИЛИ (OR)
        public static bool OR(bool a, bool b) => a || b;

        // Логическое НЕ (NOT)
        public static bool NOT(bool a) => !a;

        // Импликация (a → b)
        public static bool Implication(bool a, bool b) => !a || b;

        // Эквивалентность (a ↔ b)
        public static bool Equivalence(bool a, bool b) => a == b;
    }

    class Program
    {
        static void TestOperations()
        {
            Console.WriteLine("Тестирование логических операций:");
            Console.WriteLine("a\tb\tAND\tOR\tNOT(a)\tIMP\tEQUIV");

            bool[] values = { false, true };

            foreach (bool a in values)
            {
                foreach (bool b in values)
                {
                    Console.WriteLine($"{a}\t{b}\t" +
                        $"{LogicOperations.AND(a, b)}\t" +
                        $"{LogicOperations.OR(a, b)}\t" +
                        $"{LogicOperations.NOT(a)}\t" +
                        $"{LogicOperations.Implication(a, b)}\t" +
                        $"{LogicOperations.Equivalence(a, b)}");
                }
            }
        }

        static void Main(string[] args)
        {
            TestOperations();
        }
    }
}

