using System;

class program
{
    static void Main()
    {
        while (true)
        {
            opcao();

            Console.Write("\nDeseja reiniciar o programa? (S/N): ");
            string resposta = Console.ReadLine()?.Trim().ToUpper();

            if (resposta != "S")
            {
                break;
            }
        }

        Console.WriteLine("Encerrando. Pressione qualquer tecla para sair...");
        Console.ReadKey();
    }

    static void opcao()
    {
        double num1, num2, resultado = 0;
        char operacao;
        bool operacaoValida = true;

        // solicitar ao usuario que digite o primeiro numero
        Console.WriteLine("Digite o primeiro número: ");
        while (!double.TryParse(Console.ReadLine(), out num1))
        {
            Console.WriteLine("Entrada inválida. Digite um número válido:");
        }

        // lendo a operação desejada
        Console.WriteLine("Digite a operação desejada (+, -, *, /): ");
        string opInput = Console.ReadLine();
        while (string.IsNullOrEmpty(opInput) || opInput.Length != 1 || "+-*/".IndexOf(opInput[0]) < 0)
        {
            Console.WriteLine("Operação inválida. Digite uma das opções: + - * /");
            opInput = Console.ReadLine();
        }
        operacao = opInput[0];

        // solicitar ao usuario que digite o segundo numero
        Console.WriteLine("Digite o segundo número: ");
        while (!double.TryParse(Console.ReadLine(), out num2))
        {
            Console.WriteLine("Entrada inválida. Digite um número válido:");
        }

        // Executando o calculo de acordo com a operação escolhida
        switch (operacao)
        {
            case '+':
                resultado = num1 + num2;
                break;
            case '-':
                resultado = num1 - num2;
                break;
            case '*':
                resultado = num1 * num2;
                break;
            case '/':
                if (num2 != 0)
                {
                    resultado = num1 / num2;
                }
                else
                {
                    Console.WriteLine("Erro: Divisão por zero não é permitida.");
                    operacaoValida = false;
                }
                break;
            default:
                Console.WriteLine("Erro: Operação inválida.");
                operacaoValida = false;
                break;
        }

        // exibindo o resultado
        if (operacaoValida)
        {
            Console.WriteLine($"O resultado de {num1} {operacao} {num2} é: {resultado}");
        }
    }
}
