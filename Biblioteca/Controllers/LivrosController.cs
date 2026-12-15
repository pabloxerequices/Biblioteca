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

    // GET: /Livros/Create
    public IActionResult Create()
    {
        return View(new LivroFormViewModel { Generos = ListaGeneros() });
    }

    // POST: /Livros/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(LivroFormViewModel vm)
    {
        ValidarRegras(vm);

        if (!ModelState.IsValid)
        {
            vm.Generos = ListaGeneros();   // senão o <select> aparece vazio
            return View(vm);
        }

        _livros.Criar(ParaEntidade(vm));
        TempData["Sucesso"] = "Livro criado com sucesso!";
        return RedirectToAction(nameof(Index));   // Post/Redirect/Get
    }


    // GET: /Livros/Edit/3
    public IActionResult Edit(int id)
    {
        var livro = _livros.ObterPorId(id);
        if (livro == null) return NotFound();

        var vm = new LivroFormViewModel
        {
            Id = livro.Id,
            Titulo = livro.Titulo,
            Autor = livro.Autor,
            AnoPublicacao = livro.AnoPublicacao,
            Preco = livro.Preco,
            Lido = livro.Lido,
            GeneroId = livro.GeneroId,
            Generos = ListaGeneros()
        };
        return View(vm);
    }

    // POST: /Livros/Edit/3
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, LivroFormViewModel vm)
    {
        if (id != vm.Id || _livros.ObterPorId(id) == null) return NotFound();

        ValidarRegras(vm);

        if (!ModelState.IsValid)
        {
            vm.Generos = ListaGeneros();
            return View(vm);
        }

        _livros.Atualizar(ParaEntidade(vm));
        TempData["Sucesso"] = "Livro atualizado com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Livros/Delete/3  (página de confirmação)
    public IActionResult Delete(int id)
    {
        var livro = _livros.ObterPorId(id);
        if (livro == null) return NotFound();
        return View(Mapear(livro));
    }

    // POST: /Livros/Delete/3
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        if (_livros.ObterPorId(id) == null) return NotFound();

        _livros.Eliminar(id);
        TempData["Sucesso"] = "Livro eliminado com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    // ---------- métodos auxiliares ----------

    private void ValidarRegras(LivroFormViewModel vm)
    {
        // Regra de negócio: não pode haver dois livros com o mesmo título
        if (!string.IsNullOrWhiteSpace(vm.Titulo) && _livros.ExisteTitulo(vm.Titulo, vm.Id))
            ModelState.AddModelError(nameof(vm.Titulo), "Já existe um livro com este título.");

        if (vm.GeneroId.HasValue && _generos.ObterPorId(vm.GeneroId.Value) == null)
            ModelState.AddModelError(nameof(vm.GeneroId), "O género escolhido não existe.");
    }


    private LivroDetalheViewModel Mapear(Livro l) =>
        LivroDetalheViewModel.De(l, _generos.ObterPorId(l.GeneroId)?.Nome ?? "");

    private List<SelectListItem> ListaGeneros() =>
        _generos.ObterTodos().Select(g => new SelectListItem(g.Nome, g.Id.ToString())).ToList();

    private static Livro ParaEntidade(LivroFormViewModel vm) => new()
    {
        Id = vm.Id,
        Titulo = vm.Titulo,
        Autor = vm.Autor,
        AnoPublicacao = vm.AnoPublicacao,
        Preco = vm.Preco,
        Lido = vm.Lido,
        GeneroId = vm.GeneroId!.Value
    };
}
