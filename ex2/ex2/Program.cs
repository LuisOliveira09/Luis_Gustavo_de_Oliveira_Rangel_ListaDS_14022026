using System;

namespace EX2
{
    class Program
    {
        static void Main(string[] args)
        {
            int n1, n2;

            Console.WriteLine("Digite o menor numero:");
            n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite o maior numero:");
            n2 = int.Parse(Console.ReadLine());


            if (n1 % 2 == 0)
            {
                n1 = n1 + 1;
            }
            while (n1 <= n2)
            {

                Console.WriteLine(n1);
                n1 = n1 + 2;

            }
        }
    }
}