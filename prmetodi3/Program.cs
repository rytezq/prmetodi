using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prmetodi3
{
    internal class Program
    {
        static void FillRandom(int[] array, int min, int max)
        {
            Random r = new Random();
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = r.Next(1, 101);
            }
        }
        static int CountEvent(int[] array, int index = 0)
        {
            if(index == array.Length)
            {
                return 0; 
            }

            int kol = (array[index] % 2 == 0) ? 1 : 0;

            return kol + CountEvent(array, index + 1);
        }
        static void PrintArray(params int[] array)
        {
            for(int i  = 0; i < array.Length; i++)
            {
                Console.Write(array[i] + ", ");
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Введите диапазон");
            int min = Convert.ToInt32(Console.ReadLine());
            int max = Convert.ToInt32(Console.ReadLine());
            int[] array = new int[max - min + 1];
            FillRandom(array, min, max);
            PrintArray(array);
            Console.WriteLine($"Количество четных чисел {CountEvent(array)}");
            Console.WriteLine("Введите еще несколько чисел через пробел");
            string num = Console.ReadLine();
            string[] nums = num.Split(' ');
            Array.Resize(ref array, array.Length + nums.Length);
            for (int i = array.Length - nums.Length; i < array.Length; i++)
            {
                for (int j = 0; j < nums.Length; j++)
                {
                    array[i] = Convert.ToInt32(nums[j]);
                }
            }
            PrintArray(array);
            Console.WriteLine($"Количество четных чисел {CountEvent(array)}");
        }
    }
}
