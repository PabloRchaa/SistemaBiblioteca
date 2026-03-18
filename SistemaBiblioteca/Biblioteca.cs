using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaBiblioteca
{
    internal class Biblioteca
    {
        private List<Livro> Livros = new List<Livro>();

        //impedir cadastro duplicado
        public void CadastrarLivro(string titulo, string autor, int quantidade)
        {
            bool existe = Livros.Any(l =>
                l.Titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase) &&
                l.Autor.Equals(autor, StringComparison.OrdinalIgnoreCase));

            if (existe)
            {
                Console.WriteLine("Erro: Livro já cadastrado.");
                return;
            }

            Livro novoLivro = new Livro(titulo, autor, quantidade);
            Livros.Add(novoLivro);

            Console.WriteLine($"Livro cadastrado com sucesso! Código gerado: {novoLivro.Codigo}");
        }

        public Livro BuscarLivro(int codigo)
        {
            return Livros.Find(l => l.Codigo == codigo);
        }

        public void ListarLivros()
        {
            if (Livros.Count == 0)
            {
                Console.WriteLine("Nenhum livro cadastrado.");
                return;
            }

            Console.WriteLine("\n--- Lista de Livros ---");
            foreach (var livro in Livros)
            {
                livro.MostrarDados();
            }
        }

         //mostrar apenas disponíveis
        public void ListarDisponiveis()
        {
            var disponiveis = Livros.Where(l => l.Quantidade > 0).ToList();

            if (disponiveis.Count == 0)
            {
                Console.WriteLine("Nenhum livro disponível.");
                return;
            }

            Console.WriteLine("\n--- Livros Disponíveis ---");
            foreach (var livro in disponiveis)
            {
                livro.MostrarDados();
            }
        }

        public void RemoverLivro(int codigo)
        {
            Livro livro = BuscarLivro(codigo);

            if (livro != null)
            {
                Livros.Remove(livro);
                Console.WriteLine("Livro removido com sucesso!");
            }
            else
            {
                Console.WriteLine("Livro não encontrado.");
            }
        }

        public void EmprestarLivro(int codigo)
        {
            Livro livro = BuscarLivro(codigo);

            if (livro == null)
            {
                Console.WriteLine("Livro não encontrado.");
                return;
            }

            if (livro.Emprestar())
                Console.WriteLine("Empréstimo realizado!");
            else
                Console.WriteLine("Sem exemplares disponíveis.");
        }

        public void DevolverLivro(int codigo)
        {
            Livro livro = BuscarLivro(codigo);

            if (livro != null)
            {
                livro.Devolver();
                Console.WriteLine("Livro devolvido com sucesso!");
            }
            else
            {
                Console.WriteLine("Livro não encontrado.");
            }
        }

        //relatório
        public void GerarRelatorio()
        {
            int totalLivros = Livros.Count;
            int totalDisponiveis = Livros.Sum(l => l.Quantidade);

            Console.WriteLine("\n===== RELATÓRIO =====");
            Console.WriteLine($"Total de títulos cadastrados: {totalLivros}");
            Console.WriteLine($"Total de exemplares disponíveis: {totalDisponiveis}");
        }
    }
}