namespace Biblioteca.ViewModels;

public class LivroIndexViewModel
{
    public string? Pesquisa { get; set; }
    public List<LivroDetalheViewModel> Livros { get; set; } = new();
}
