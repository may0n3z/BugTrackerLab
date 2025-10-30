using System;
using System.Linq;

namespace BugTrackerLab
{
    public static class ArrayCalculator
    {
        // Метод для вычисления среднего арифметического 
        public static double CalculateAverage(int[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
                return 0;

            double sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            return sum / numbers.Length;
        }

        // Метод для вычисления медианы (СОДЕРЖИТ БАГ) 
        public static double CalculateMedian(int[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
                return 0;

            // БАГ: Используется неправильная логика для массивов с четным количеством элементов.
            // Вместо усреднения двух центральных элементов, просто берется левый из них. 
            Array.Sort(numbers);
            int middleIndex = numbers.Length / 2;

            return numbers[middleIndex]; // Здесь ошибка для четных массивов.
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            int[] testArray1 = { 1, 2, 3, 4, 5 }; // Нечетный массив: медиана = 3
            int[] testArray2 = { 1, 2, 3, 4 }; // Четный массив: медиа на должна быть(2 + 3) / 2 = 2.5
        
            Console.WriteLine("Тест 1 (Нечетный массив [1,2,3,4,5]):");
            Console.WriteLine($"Среднее: {ArrayCalculator.CalculateAverage(testArray1)}");
            Console.WriteLine($"Медиана: {ArrayCalculator.CalculateMedian(testArray1)}");
            Console.WriteLine("\nТест 2 (Четный массив [1,2,3,4]):");
            Console.WriteLine($"Среднее: {ArrayCalculator.CalculateAverage(testArray2)}");
            Console.WriteLine($"Медиана: {ArrayCalculator.CalculateMedian(testArray2)}"); // Выведет 3, но должно быть 2.5 
        }
    }
}