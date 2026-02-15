using System;

namespace EX4
{
    class Program
    {
        static void Main(string[] args)
        {
            int c = 0;
            double s = 0;

            while (c < 10)
            {
              Console.WriteLine("Digite a nota" + (c + 1) + ":");
               double N =
                double.Parse(Console.ReadLine());

                { 
                    if (N >= 0 && N <= 10)

                    {
                        s += N;
                        c ++;
                    }
                    else
                    {
                        Console.WriteLine("Nota invalida, digite um numero entre 0 e 10\n");
                    }

                }
            }
           double m = s / 10;
            Console.WriteLine("\nMedia das notas = " + m.ToString("F2"));
        }
    }
}