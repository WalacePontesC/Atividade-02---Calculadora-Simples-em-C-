using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        int totalOperacoes = 0;
        int totalErros = 0;
        string resposta = "sim";

        while (resposta.Trim().ToLower() == "sim")
        {
            Console.WriteLine("Data e Hora atuais: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
            Console.WriteLine("Bem-vindo à Calculadora Simples!  :)");
            Console.WriteLine("--------------------------------------------------------------------------------");
            Console.WriteLine("                                -=[Menu de Operação]=-               ");
            Console.WriteLine(" ");
            Console.WriteLine("                                1 - Soma[+]");
            Console.WriteLine("                                2 - Subtração[-]");
            Console.WriteLine("                                3 - Multiplicação[×]");
            Console.WriteLine("                                4 - Divisão[÷]");
            Console.WriteLine("                                5 - Módulo[%]");
            Console.WriteLine("                                6 - Sair ");
            Console.WriteLine("--------------------------------------------------------------------------------");
            Console.WriteLine(" ");
            Console.Write("Digite a opção desejada: ");
            string opcao = Console.ReadLine().Trim();

            if (opcao == "6")
                break;

            Console.Write("Digite o primeiro número: ");
            if (!double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out double num1))
            {
                Console.WriteLine("Entrada inválida!");
                totalErros++;
                continue;
            }

            Console.Write("Digite o segundo número: ");
            if (!double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out double num2))
            {
                Console.WriteLine("Entrada inválida! ;-;");
                totalErros++;
                continue;
            }

            double resultado = 0;
            bool operacaoValida = true;

            switch (opcao)
            {
                case "1":
                    resultado = num1 + num2;
                    break;
                case "2":
                    resultado = num1 - num2;
                    break;
                case "3":
                    resultado = num1 * num2;
                    break;
                case "4":
                    if (num2 == 0)
                    {
                        Console.WriteLine("Divisão por zero não permitida!  >:( ");
                        operacaoValida = false;
                        totalErros++;
                    }
                    else
                        resultado = num1 / num2;
                    break;
                case "5":
                    if (num2 == 0)
                    {
                        Console.WriteLine("Módulo por zero não permitido!  >:0 ");
                        operacaoValida = false;
                        totalErros++;
                    }
                    else
                        resultado = num1 % num2;
                    break;
                default:
                    Console.WriteLine("Opção inválida!  :(");
                    operacaoValida = false;
                    totalErros++;
                    break;
            }

            if (operacaoValida)
            {
                totalOperacoes++;

                if (resultado % 1 == 0)
                    Console.WriteLine("Resultado: " + resultado.ToString("F0", new CultureInfo("pt-BR")));
                else
                    Console.WriteLine("Resultado: " + resultado.ToString("F2", new CultureInfo("pt-BR")));
            }

            Console.WriteLine($"\nOperações válidas: {totalOperacoes}");
            Console.WriteLine($"Erros encontrados: {totalErros}");

            Console.Write("\nDeseja continuar calculando? (sim/não): ");
            resposta = Console.ReadLine();
        }

        Console.WriteLine("\nResumo Final:");
        Console.WriteLine($"Total de operações realizadas: {totalOperacoes}");
        Console.WriteLine($"Total de erros encontrados: {totalErros}");
        Console.WriteLine("Obrigado por usar a Calculado colequinha, Use novamente sempre que precisar! :D ");
    }
}
