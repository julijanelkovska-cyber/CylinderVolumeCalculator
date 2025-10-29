using System;

namespace Assignement1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const double PI = 3.14;
            double rSquared = 10 * 10;
            double H = 50;
            double V = rSquared * PI * H;

            Console.WriteLine(V);
        }
    }
}
