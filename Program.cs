using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the temperature in Celcius: ");
            string input = Console.ReadLine();

            if (float.TryParse(input, out float tempInCelsius));

            if (tempInCelsius >= 100 && tempInCelsius <= 100)
            {
                float fahrenheit = (tempInCelsius * 9 / 5) + 32;
                Console.WriteLine($"Temperature in Fahrenheit: {fahrenheit}");
            } else {
                Console.WriteLine("Invalid Temperature. Must be between -100 and 100");
            }
        }
    }
}
