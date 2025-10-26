using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calc
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double a, b, add, sub, mul, sin1, sin2, cos;
            Console.WriteLine("Введите первое число: ");
            a = double.Parse(Console.ReadLine());
            Console.WriteLine("Введите второе число: ");
            b = double.Parse(Console.ReadLine());
            add = a + b;
            Console.WriteLine($"Сумма = {add}");
            sub = a - b;
            Console.WriteLine($"Разность = {sub}");
            mul = a * b;
            Console.WriteLine($"Умножение = {mul}");
            sin1 = Math.Sin(a);
            Console.WriteLine($"Синус первого числа = {sin1}");
            sin2 = Math.Sin(b);
            Console.WriteLine($"Синус второго числа = {sin2}");
        }
    }
}