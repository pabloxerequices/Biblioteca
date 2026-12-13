using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Biblioteca.ViewModels;

public class LivroFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O título deve ter entre 2 e 100 caracteres.")]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = "";

    [Required(ErrorMessage = "O autor é obrigatório.")]
    [StringLength(60, ErrorMessage = "Máximo de 60 caracteres.")]
    [Display(Name = "Autor")]
    public string Autor { get; set; } = "";

    [Range(1000, 2100, ErrorMessage = "O ano deve estar entre 1000 e 2100.")]
    [Display(Name = "Ano de publicação")]
    public int AnoPublicacao { get; set; } = DateTime.Now.Year;

    [Range(0.01, 1000, ErrorMessage = "O preço deve estar entre 0.01 e 1000.")]
    [Display(Name = "Preço (€)")]
    public decimal Preco { get; set; }

    [Display(Name = "Já li")]
    public bool Lido { get; set; }

    [Required(ErrorMessage = "Escolhe um género.")]
    [Display(Name = "Género")]
    public int? GeneroId { get; set; }

    [ValidateNever]   // a lista não vem do formulário; sem isto o ModelState dava erro
    public List<SelectListItem> Generos { get; set; } = new();
}
