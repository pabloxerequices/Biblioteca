using Biblioteca.Services;
using Biblioteca.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Controllers;

public class HomeController : Controller
{
    private readonly ILivroService _livros;
    private readonly IGeneroService _generos;

    public HomeController(ILivroService livros, IGeneroService generos)
    {
        _livros = livros;
        _generos = generos;
    }

    public IActionResult Index()
    {
        var vm = new HomeViewModel
        {
            TotalLivros = _livros.ObterTodos().Count,
            TotalGeneros = _generos.ObterTodos().Count
        };
        return View(vm);
    }

    public IActionResult Error() => View();
}
