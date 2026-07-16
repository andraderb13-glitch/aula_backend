using System;

class Program
{
    static void Executar()
    {
        Console.WriteLine("Por favor, diga seu nome: ");
        string nome = Console.ReadLine();

        Console.WriteLine("diga sua idade: ");
        int idade = int.Parse(Console.ReadLine());

        if (idade >= 18)
        {
            Console.WriteLine($"Olá {nome}, você é velho.");
        }
        else
        {
            Console.WriteLine($"Olá {nome}, você é só um nenem .");
        }

        if (idade >= 13 && idade < 18)
        {
            Console.WriteLine($"Olá {nome}, você é um adolescente.");
        }
        else if (idade >= 0 && idade < 13)
        {
            Console.WriteLine($"Olá {nome}, você é uma criança.");
        }
    }
}


