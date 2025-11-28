using System;
using System.Diagnostics;
using System.Linq;

namespace BinarySearch
{
    public class SearchAlgorithms
    {
        // Бинарный поиск
        public static int BinarySearch(int[] array, int target)
        {
            int left = 0;
            int right = array.Length - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;

                if (array[mid] == target)
                    return mid;
                else if (array[mid] < target)
                    left = mid + 1;
                else
                    right = mid - 1;
            }

            return -1;
        }

        // Генерация случайного массива
        public static int[] GenerateRandomArray(int size, int minValue = 1, int maxValue = 1000)
        {
            Random random = new Random();
            int[] array = new int[size];

            for (int i = 0; i < size; i++)
            {
                array[i] = random.Next(minValue, maxValue);
            }

            Array.Sort(array); 
            return array;
        }

        public static void MeasurePerformance(int[] array, int target)
        {
            Stopwatch stopwatch = new Stopwatch();

            stopwatch.Start();
            int binaryResult = BinarySearch(array, target);
            stopwatch.Stop();
            long binaryTime = stopwatch.ElapsedTicks;

            // Стандартный поиск
            stopwatch.Restart();
            int standardResult = Array.IndexOf(array, target);
            stopwatch.Stop();
            long standardTime = stopwatch.ElapsedTicks;

            Console.WriteLine($"Цель: {target}");
            Console.WriteLine($"Бинарный поиск: индекс {binaryResult}, время: {binaryTime} тиков");
            Console.WriteLine($"Стандартный поиск: индекс {standardResult}, время: {standardTime} тиков");
            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Сравнение бинарного и стандартного поиска");

            int[] array = SearchAlgorithms.GenerateRandomArray(10000);

            SearchAlgorithms.MeasurePerformance(array, array[500]);  
            SearchAlgorithms.MeasurePerformance(array, array[999]);   
            SearchAlgorithms.MeasurePerformance(array, -1);           
        }
    }
}
