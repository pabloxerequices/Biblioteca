using Biblioteca.Models;

namespace Biblioteca.Services;

public class LivroService : ILivroService
{
    private readonly List<Livro> _livros;

    public LivroService()
    {
        // Dados iniciais (seed): os GeneroId existem no GeneroService
        _livros = new()
        {
            new() { Id = 1, Titulo = "Os Maias", Autor = "Eça de Queirós", AnoPublicacao = 1888, Preco = 14.90m, Lido = true, GeneroId = 1 },
            new() { Id = 2, Titulo = "Ensaio sobre a Cegueira", Autor = "José Saramago", AnoPublicacao = 1995, Preco = 16.50m, Lido = false, GeneroId = 1 },
            new() { Id = 3, Titulo = "O Hobbit", Autor = "J. R. R. Tolkien", AnoPublicacao = 1937, Preco = 12.00m, Lido = true, GeneroId = 2 },
            new() { Id = 4, Titulo = "Harry Potter e a Pedra Filosofal", Autor = "J. K. Rowling", AnoPublicacao = 1997, Preco = 13.75m, Lido = false, GeneroId = 2 },
            new() { Id = 5, Titulo = "Clean Code", Autor = "Robert C. Martin", AnoPublicacao = 2008, Preco = 35.00m, Lido = false, GeneroId = 3 }
        };
    }

    public List<Livro> ObterTodos(string? pesquisa = null)
    {
        if (string.IsNullOrWhiteSpace(pesquisa))
            return _livros;

        return _livros.Where(l =>
            l.Titulo.Contains(pesquisa, StringComparison.OrdinalIgnoreCase) ||
            l.Autor.Contains(pesquisa, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public Livro? ObterPorId(int id) => _livros.FirstOrDefault(l => l.Id == id);

    public List<Livro> ObterPorGenero(int generoId) =>
        _livros.Where(l => l.GeneroId == generoId).ToList();

    public void Criar(Livro livro)
    {
        livro.Id = _livros.Count == 0 ? 1 : _livros.Max(l => l.Id) + 1;
        _livros.Add(livro);
    }

    public void Atualizar(Livro livro)
    {
        var existente = ObterPorId(livro.Id);
        if (existente == null) return;

        existente.Titulo = livro.Titulo;
        existente.Autor = livro.Autor;
        existente.AnoPublicacao = livro.AnoPublicacao;
        existente.Preco = livro.Preco;
        existente.Lido = livro.Lido;
        existente.GeneroId = livro.GeneroId;
    }

    public void Eliminar(int id)
    {
        var livro = ObterPorId(id);
        if (livro != null) _livros.Remove(livro);
    }

    public bool ExisteTitulo(string titulo, int? ignorarId = null) =>
        _livros.Any(l => l.Titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase)
                         && l.Id != ignorarId);
}
