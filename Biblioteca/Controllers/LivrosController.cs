using Biblioteca.Models;
using Biblioteca.Services;
using Biblioteca.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Biblioteca.Controllers;

public class LivrosController : Controller
{
    private readonly ILivroService _livros;
    private readonly IGeneroService _generos;

    public LivrosController(ILivroService livros, IGeneroService generos)
    {
        _livros = livros;
        _generos = generos;
    }

    // GET: /Livros?pesquisa=maias
    public IActionResult Index(string? pesquisa)
    {
        var vm = new LivroIndexViewModel
        {
            Pesquisa = pesquisa,
            Livros = _livros.ObterTodos(pesquisa).Select(Mapear).ToList()
        };
        return View(vm);
    }

    // GET: /Livros/Details/3
    public IActionResult Details(int id)
    {
        var livro = _livros.ObterPorId(id);
        if (livro == null) return NotFound();
        return View(Mapear(livro));
    }

   

    

    

  
    

    

    // ---------- métodos auxiliares ----------

    

    private LivroDetalheViewModel Mapear(Livro l) =>
        LivroDetalheViewModel.De(l, _generos.ObterPorId(l.GeneroId)?.Nome ?? "");

    private List<SelectListItem> ListaGeneros() =>
        _generos.ObterTodos().Select(g => new SelectListItem(g.Nome, g.Id.ToString())).ToList();

    
}
