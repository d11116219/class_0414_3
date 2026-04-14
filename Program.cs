using System;
using System.Security.Cryptography.X509Certificates;

namespace Class_0414_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 20;

            Console.WriteLine(a);

            Caller c = new Caller();

            c.show(a);
        }
    }
}