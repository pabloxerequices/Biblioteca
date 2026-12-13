using Biblioteca.Models;

namespace Biblioteca.ViewModels;

public class LivroDetalheViewModel
{
    public int Id { get; set; }
    public string Titulo { get; set; } = "";
    public string Autor { get; set; } = "";
    public int AnoPublicacao { get; set; }
    public decimal Preco { get; set; }
    public bool Lido { get; set; }
    public string GeneroNome { get; set; } = "";

    public static LivroDetalheViewModel De(Livro l, string generoNome) => new()
    {
        Id = l.Id,
        Titulo = l.Titulo,
        Autor = l.Autor,
        AnoPublicacao = l.AnoPublicacao,
        Preco = l.Preco,
        Lido = l.Lido,
        GeneroNome = generoNome
    };
}
