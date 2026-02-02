// See https://aka.ms/new-console-template for more information

using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World-------------------!");
            int[] myNum = { 10, 20, 30, 40 };

            foreach (var item in myNum)
            {
                Console.WriteLine(item);
            }

        }
    }
}