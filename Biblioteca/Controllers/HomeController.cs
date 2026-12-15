using Biblioteca.Models;
using Biblioteca.Services;
using Biblioteca.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Biblioteca.Controllers
{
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
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
