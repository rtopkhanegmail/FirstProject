using System;
using System.Collections.Generic;

namespace PracticeTest
{
    class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello World!");
            List<int> inputs = new List<int>();

            for (int i = 0; i < 5; i++)
            {
                Console.Write("Enter your input: ");
                var input = Int32.Parse(Console.ReadLine());
                inputs.Add(input);
            };

            inputs.Sort();
            inputs.Reverse();
            var newnumber="";
            for (int i = 0; i < 5; i++)
            {
                string items = inputs[i].ToString();
                newnumber += items + ',';
            }
            Console.WriteLine(newnumber);
            Console.ReadLine();
        }
    }
}
