using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module_5._0
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1

            //Fraction frac1 = new Fraction(3, 4);
            //Fraction frac2 = new Fraction(2, 5);

            //Fraction sum = frac1 + frac2;
            //Fraction difference = frac1 - frac2;
            //Fraction product = frac1 * frac2;
            //Fraction division = frac1 / frac2;

            //Console.WriteLine($"Sum: {sum}");
            //Console.WriteLine($"Difference: {difference}");
            //Console.WriteLine($"Product: {product}");
            //Console.WriteLine($"Division: {division}");

            // 2

            Product apple = new Product("Apple", 10, 5.5m);
            Product banana = new Product("Banana", 8, 5.5m);

            Console.WriteLine(apple);
            Console.WriteLine(banana);

            apple = apple + 5;
            banana = banana - 3;

            Console.WriteLine(apple);
            Console.WriteLine(banana);

            Console.WriteLine(apple == banana);
            Console.WriteLine(apple != banana);
            Console.WriteLine(apple > banana);
            Console.WriteLine(apple < banana);
        }
    }
}
