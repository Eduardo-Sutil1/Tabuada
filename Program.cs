using System;

class Program
{
    static void Main()
    {
        int opcao;

        do
        {
            Console.WriteLine("=== MENU TABUADA ===");
            Console.WriteLine("1 - Gerar tabuada de um número");
            Console.WriteLine("2 - Gerar todas as tabuadas de 1 a 10");
            Console.WriteLine("3 - Sair");
            Console.Write("Escolha uma opção: ");
            opcao = Convert.ToInt32(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    Console.Write("\nDigite um número: ");
                    int numero = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine($"\nTabuada do {numero}:");
                    for (int i = 1; i <= 10; i++)
                    {
                        Console.WriteLine($"{numero} x {i} = {numero * i}");
                    }
                    Console.WriteLine();
                    break;

                case 2:
                    Console.WriteLine("\nTabuadas de 1 a 10:");
                    for (int n = 1; n <= 10; n++)
                    {
                        Console.WriteLine($"\nTabuada do {n}:");
                        for (int i = 1; i <= 10; i++)
                        {
                            Console.WriteLine($"{n} x {i} = {n * i}");
                        }
                    }
                    Console.WriteLine();
                    break;

                case 3:
                    Console.WriteLine("\nSaindo do programa...");
                    break;

                default:
                    Console.WriteLine("\nOpção inválida! tente novamente. \n");
                    break;
            }

            if (opcao != 3)
            {
                Console.WriteLine("\nPressione ENTER para continuar...");
                Console.ReadLine();
                Console.Clear();
            }

        } while (opcao != 3);

        Console.WriteLine("\nObrigado por usar o programa!");
    } 
}