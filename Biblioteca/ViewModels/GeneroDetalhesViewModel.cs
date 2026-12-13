using Biblioteca.Models;

namespace Biblioteca.ViewModels;

public class GeneroDetalhesViewModel
{
    public Genero Genero { get; set; } = null!;
    public List<Livro> Livros { get; set; } = new();
}
