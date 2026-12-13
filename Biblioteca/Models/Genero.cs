using System.ComponentModel.DataAnnotations;
namespace Biblioteca.Models;

public class Genero
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 50 caracteres.")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = "";

    [StringLength(200, ErrorMessage = "Máximo de 200 caracteres.")]
    [Display(Name = "Descrição")]
    public string? Descricao { get; set; }

    [Display(Name = "Data de criação")]
    public DateTime DataCriacao { get; set; }

    [Display(Name = "Ativo")]
    public bool Ativo { get; set; } = true;
}