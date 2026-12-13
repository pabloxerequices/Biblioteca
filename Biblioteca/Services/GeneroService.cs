using Biblioteca.Models;
namespace Biblioteca.Services;

public class GeneroService : IGeneroService
{
    private readonly List<Genero> _generos;

    public GeneroService()
    {
        _generos = new()
        {
            new() { Id = 1, Nome = "Romance", Descricao = "Histórias de amor e de sociedade", DataCriacao = new DateTime(2026, 9, 1), Ativo = true },
            new() { Id = 2, Nome = "Fantasia", Descricao = "Mundos mágicos e aventuras", DataCriacao = new DateTime(2026, 9, 1), Ativo = true },
            new() { Id = 3, Nome = "Tecnologia", Descricao = "Programação e informática", DataCriacao = new DateTime(2026, 9, 2), Ativo = true }
        };
    }

    public List<Genero> ObterTodos() => _generos;

    public Genero? ObterPorId(int id) => _generos.FirstOrDefault(g => g.Id == id);

    public void Criar(Genero genero)
    {
        genero.Id = _generos.Count == 0 ? 1 : _generos.Max(g => g.Id) + 1;
        _generos.Add(genero);
    }
}
