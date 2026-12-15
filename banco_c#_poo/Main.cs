using System;
using System.Collections.Generic;
using System.Text;

class programa_ex
{
    static void Main()
    {
        Console.WriteLine("digite qual conta voce deseja criar: 1-banco normal 2-banco com juros 3-banco com limite");
        while (true)
        {
            Console.WriteLine("digite o numero do banco que deseja criar");
            Console.WriteLine("1-banco normal 2-banco com juros 3-banco com limite");
            string nome_banco = Console.ReadLine();
            switch (nome_banco)
            {
                case "1":
                    Banco b = new Banco();
                    break;
                case "2":
                    conta_poupança cp = new conta_poupança();
                    break;
                case "3":
                    conta_corrente cc = new conta_corrente();
                    break;
                default:
                    Console.WriteLine("opção invalida");
                    break;
            }
        }


    }
}
