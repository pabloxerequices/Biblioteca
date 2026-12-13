using Biblioteca.Models;

namespace Biblioteca.Services;

public interface ILivroService
{
    List<Livro> ObterTodos(string? pesquisa = null);
    Livro? ObterPorId(int id);
    List<Livro> ObterPorGenero(int generoId);
    void Criar(Livro livro);
    void Atualizar(Livro livro);
    void Eliminar(int id);
    bool ExisteTitulo(string titulo, int? ignorarId = null);
}
