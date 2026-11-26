using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    class Program
    {
        static void Main(string[] args)
        {
            int x = 10, y = 5;
            int a = 10, b = 5;
           Console.WriteLine($"Исходные значения x = {x}, y = {y}");

            SwapwithoutRef(a, b);
            Console.WriteLine($"После SwapwithoutRef a = {a}, b = {b}");

            SwapwithRef(ref x, ref y);
            Console.WriteLine($"После SwapwithRef x = {x}, y = {y}");

            Console.ReadKey();
        }
        public static void SwapwithoutRef(int a, int b)
        {
            int temp = a;
            a = b;
            b = temp;
            Console.WriteLine($"Внутри SwapwithoutRef a = {a}, b = {b}");
        }

       public static void SwapwithRef(ref int x,ref int y)
       {
         int temp = x;
          x = y;
          y = temp;
            Console.WriteLine($"Внутри SwapwithRef a = {x}, b = {y}");
        }
    }
}
