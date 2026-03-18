using System;

namespace SistemaBiblioteca
{
    public class Livro
    {
        private static int contadorCodigo = 1; // contador automático

        public int Codigo { get; private set; } 
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int Quantidade { get; private set; }

        public Livro(string titulo, string autor, int quantidade)
        {
            Codigo = contadorCodigo++;
            Titulo = titulo;
            Autor = autor;
            Quantidade = quantidade < 0 ? 0 : quantidade;
        }

        public bool Emprestar()
        {
            if (Quantidade > 0)
            {
                Quantidade--;
                return true;
            }
            return false;
        }

        public void Devolver()
        {
            Quantidade++;
        }

        public void MostrarDados()
        {
            Console.WriteLine($"Código: {Codigo.ToString().PadRight(5)} | " +
                              $"Título: {Titulo.PadRight(20)} | " +
                              $"Autor: {Autor.PadRight(15)} | " +
                              $"Disponível: {Quantidade}");
        }
    }
}