using System;
using System.Diagnostics.Contracts;
using Microsoft.VisualBasic;

namespace Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Menu();
            }
        }
        static void Menu()
        {
            Console.Clear();
            Console.WriteLine("digite 1 para somar 2 para subtrair 3 para multiplicar 4 para dividir 0 para sair");
            var valo = Console.ReadLine();
            // if (valo == "1")
            //     Soma();
            // else if (valo == "2")
            //     Subtracao();
            // else if (valo == "3")
            //     Multiplicacao();
            // else if (valo == "4")
            //     Divisao();
            // else if (valo == "0")
            //     System.Environment.Exit(0);
            // else
            //     Console.WriteLine("invalido");
            // Console.ReadLine();

            switch (int.Parse(valo))
            {
                case 1: Soma(); break;
                case 2: Subtracao(); break;
                case 3: Multiplicacao(); break;
                case 4: Divisao(); break;
                case 0: System.Environment.Exit(0); break;
                default: Menu(); break;

            }

        }

        static void Soma()
        {
            Console.Clear();
            Console.WriteLine("Primeiro numero:");
            float v1 = float.Parse(Console.ReadLine());

            Console.WriteLine("Segundo numero:");
            float v2 = float.Parse(Console.ReadLine());

            float resultado = v1 + v2;
            Console.WriteLine($"o resultado da soma é :{resultado}");

        }

        static void Subtracao()
        {
            Console.Clear();
            Console.WriteLine("Primeiro numero:");
            float v1 = float.Parse(Console.ReadLine());

            Console.WriteLine("Segundo numero:");
            float v2 = float.Parse(Console.ReadLine());

            float resultado = v1 - v2;
            Console.WriteLine($"o resultado da subtracao é :{resultado}");

        }

        static void Divisao()
        {
            Console.Clear();
            Console.WriteLine("Primeiro numero:");
            float v1 = float.Parse(Console.ReadLine());

            Console.WriteLine("Segundo numero:");
            float v2 = float.Parse(Console.ReadLine());

            if (v2 != 0)
            {
                float resultado = v1 / v2;
                Console.WriteLine($"o resultado da divisao é :{resultado}");
            }
            else
                Console.WriteLine("nao pode dividir por zero");

        }

        static void Multiplicacao()
        {
            Console.Clear();
            Console.WriteLine("Primeiro numero:");
            float v1 = float.Parse(Console.ReadLine());

            Console.WriteLine("Segundo numero:");
            float v2 = float.Parse(Console.ReadLine());

            float resultado = v1 * v2;
            Console.WriteLine($"o resultado da multiplicacao é :{resultado}");

        }

    }

}