using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prmetodi
{
    internal class Program
    {
        static void Swap(ref int a, ref int b)
        {
            int c = a;
            a = b;
            b = c;
            Console.WriteLine($"После обмена a = {a}, b = {b}");
        }
        static void Divide(int dividend, int divisor, out int quotient,out int remainder)
        {
            quotient = dividend / divisor;
            remainder = dividend % divisor;
        }
        static void Main(string[] args)
        {
            Console.WriteLine($"Введите два числа");
            int a = Convert.ToInt32(Console.ReadLine());
            int b = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"До обмена: a = {a}, b = {b}");
            Swap(ref a, ref b);
            Console.WriteLine($"Введите делимое");
            int dividend = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Введите делитель");
            int divisor = Convert.ToInt32(Console.ReadLine());
            Divide(dividend, divisor, out int c, out int d);
            Console.WriteLine($"Чатсное = {c}, остаток = {d}");
        }
    }
}
