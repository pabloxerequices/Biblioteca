namespace Biblioteca.Models;

public class Livro
{
    public int Id { get; set; }
    public string Titulo { get; set; } = "";
    public string Autor { get; set; } = "";
    public int AnoPublicacao { get; set; }
    public decimal Preco { get; set; }
    public bool Lido { get; set; }
    public int GeneroId { get; set; }   // ligação 1:N
}