using Biblioteca.Models;
namespace Biblioteca.Services;

public interface IGeneroService
{
    List<Genero> ObterTodos();
    Genero? ObterPorId(int id);
    void Criar(Genero genero);
}