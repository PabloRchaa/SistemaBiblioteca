using System;
using SistemaBiblioteca;

internal class Program
{
    private static void Main(string[] args)
    {
        Biblioteca biblioteca = new Biblioteca();
        int opcao = 0;

        while (opcao != 8)
        {
            DesenharCabecalho();
            DesenharMenu();

            Console.Write("Escolha uma opção: ");
            if (!int.TryParse(Console.ReadLine(), out opcao)) 
                continue;
             
            Console.Clear();

            switch (opcao)
            {
                case 1:
                    DesenharCabecalho(); 
                    Console.WriteLine("CADASTRO DE LIVRO\n");

                    Console.Write("Título: ");
                    string titulo = Console.ReadLine();

                    Console.Write("Autor: ");
                    string autor = Console.ReadLine();

                    Console.Write("Quantidade: ");
                    if (int.TryParse(Console.ReadLine(), out int qtd))
                        biblioteca.CadastrarLivro(titulo, autor, qtd);

                    Pausar();
                    break;

                case 2:
                    DesenharCabecalho();
                    Console.WriteLine("EMPRÉSTIMO\n");

                    Console.Write("Código do livro: ");
                    if (int.TryParse(Console.ReadLine(), out int codEmp))
                        biblioteca.EmprestarLivro(codEmp);

                    Pausar();
                    break;

                case 3:
                    DesenharCabecalho();
                    Console.WriteLine("DEVOLUÇÃO\n");

                    Console.Write("Código do livro: ");
                    if (int.TryParse(Console.ReadLine(), out int codDev))
                        biblioteca.DevolverLivro(codDev);

                    Pausar();
                    break;

                case 4:
                    DesenharCabecalho();
                    Console.WriteLine("LISTA DE LIVROS\n");
                    biblioteca.ListarLivros();
                    Pausar();
                    break;

                case 5:
                    DesenharCabecalho();
                    Console.WriteLine("LIVROS DISPONÍVEIS\n");
                    biblioteca.ListarDisponiveis();
                    Pausar();
                    break;

                case 6:
                    DesenharCabecalho();
                    Console.WriteLine("REMOVER LIVRO\n");

                    Console.Write("Código do livro: ");
                    if (int.TryParse(Console.ReadLine(), out int codRem))
                        biblioteca.RemoverLivro(codRem);

                    Pausar();
                    break;

                case 7:
                    DesenharCabecalho();
                    Console.WriteLine("RELATÓRIO GERAL\n");
                    biblioteca.GerarRelatorio();
                    Pausar();
                    break;

                case 8:
                    Console.WriteLine("\nEncerrando sistema...");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    Pausar();
                    break;
            }
        }
    }

    static void DesenharCabecalho()
    {
        Console.Clear();

        Console.WriteLine("╔════════════════════════════════════════════╗"); 
        Console.WriteLine("║        SISTEMA DE GERENCIAMENTO            ║");
        Console.WriteLine("║              BIBLIOTECA                    ║"); 
        Console.WriteLine("╚════════════════════════════════════════════╝");

        Console.WriteLine();
    }

    static void DesenharMenu()
    {
        Console.WriteLine("┌──────────────── MENU ────────────────┐");
        Console.WriteLine("│ 1 - Cadastrar Livro                  │");
        Console.WriteLine("│ 2 - Emprestar Livro                  │");
        Console.WriteLine("│ 3 - Devolver Livro                   │");
        Console.WriteLine("│ 4 - Listar Todos                     │");
        Console.WriteLine("│ 5 - Listar Disponíveis               │");
        Console.WriteLine("│ 6 - Remover Livro                    │");
        Console.WriteLine("│ 7 - Relatório Geral                  │");
        Console.WriteLine("│ 8 - Sair                             │");
        Console.WriteLine("└──────────────────────────────────────┘");

        Console.WriteLine();
    }

    static void Pausar()
    {
        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
    }
}
