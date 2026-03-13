using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace prmetodi2
{
    internal class Program
    {
        static void FindMinMax(out int min, out int max, params int[] numbers)
        {
            if (numbers.Length == 0)
            {
                min = int.MinValue;
                max = int.MaxValue;
                Console.WriteLine("Ошибка массив пуст!!");
            }
            min = numbers[0];
            max = numbers[0];
            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] < min)
                    min = numbers[i];
                
                if (numbers[i] > max)
                    max = numbers[i];
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Введите несколько целых чисел через пробел");
            string num = Console.ReadLine();
            string[] nums = num.Split(' ');
            int[] numbers = new int[nums.Length];
            for (int i = 0; i < nums.Length; i++)
            {
                numbers[i] = int.Parse(nums[i]);
            }
            FindMinMax(out int min, out int max, numbers);

            Console.WriteLine($"Максимальоное число = {max}, минимальное число = {min}");
            
        }
    }
}
