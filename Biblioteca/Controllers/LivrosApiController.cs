using Biblioteca.Models;
using Biblioteca.Services;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Controllers;

[ApiController]
[Route("api/livros")]
public class LivrosApiController : ControllerBase
{
    private readonly ILivroService _livros;

    public LivrosApiController(ILivroService livros)
    {
        _livros = livros;
    }

    // GET /api/livros
    [HttpGet]
    public ActionResult<List<Livro>> Get() => Ok(_livros.ObterTodos());

    // GET /api/livros/3  (404 se não existir)
    [HttpGet("{id:int}")]
    public ActionResult<Livro> Get(int id)
    {
        var livro = _livros.ObterPorId(id);
        if (livro == null) return NotFound();
        return Ok(livro);
    }
}
