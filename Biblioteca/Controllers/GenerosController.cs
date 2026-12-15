using Biblioteca.Models;
using Biblioteca.Services;
using Biblioteca.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Controllers;

public class GenerosController : Controller
{
    private readonly IGeneroService _generos;
    private readonly ILivroService _livros;

    public GenerosController(IGeneroService generos, ILivroService livros)
    {
        _generos = generos;
        _livros = livros;
    }

    public IActionResult Index() => View(_generos.ObterTodos());

    public IActionResult Details(int id)
    {
        var genero = _generos.ObterPorId(id);
        if (genero == null) return NotFound();

        var vm = new GeneroDetalhesViewModel
        {
            Genero = genero,
            Livros = _livros.ObterPorGenero(id)   // livros que pertencem a este género
        };
        return View(vm);
    }

    public IActionResult Create() => View(new Genero());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Nome,Descricao,Ativo")] Genero genero)
    {
        if (!ModelState.IsValid) return View(genero);

        genero.DataCriacao = DateTime.Now;
        _generos.Criar(genero);
        TempData["Sucesso"] = "Género criado com sucesso!";
        return RedirectToAction(nameof(Index));
    }
}
