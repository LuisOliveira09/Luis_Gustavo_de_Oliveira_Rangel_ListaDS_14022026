using System;

namespace EX7
{
    class Program
    {
        static void Main(string[] args)
        {
            int d1, d2, m1, m2;

            Console.WriteLine("Digite o aniversario da primeira pessoa");

            Console.Write("Dia:");
            d1 = int.Parse(Console.ReadLine());
            Console.Write("Mes:");
            m1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite o aniversario da segunda pessoa");

            Console.Write("Dia:");
            d2 = int.Parse(Console.ReadLine());
            Console.Write("Mes:");
            m2 = int.Parse(Console.ReadLine());

            if (m1 < m2)
            {
             Console.WriteLine("a primeira pessoa faz aniversario antes");
            }
            else if (m2 < m1) 
            {
             Console.WriteLine("a segunda pessoa faz aniversario antes");
            }
            else
            {
                if (d1 < d2)
                {
                    Console.WriteLine("a primeira pessoa faz aniversario antes");
                }
                else if (d2 < d1)
                {
                    Console.WriteLine("a segunda pessoa faz aniversario antes");
                }
                else 
                { 
                    Console.WriteLine("Ambos fazem aniversario no mesmo dia"); 
                }
                
                
            }
            
            

        }

    }
}