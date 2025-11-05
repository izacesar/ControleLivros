using ControleLivros.Data;
using ControleLivros.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ControleLivros.Controllers;

public class LivrosController : Controller
{
    private readonly AppDbContext _context;
    public LivrosController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var livros = _context.Livros.ToList();
        return View(livros);
    }

    public IActionResult Create()
    {
        ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nome");
        return View();
    }

    [HttpPost]

    public IActionResult Create(Livro livro)
    {
        if (ModelState.IsValid)
        {
            _context.Livros.Add(livro);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(livro);
    }

    public IActionResult Edit(int id)
    {
        var livro = _context.Livros.Find(id);
        return View(livro);
    }

    [HttpPost]
    public IActionResult Edit(Livro livro)
    {
        if (ModelState.IsValid)
        {
            _context.Livros.Update(livro);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(livro);
    }
    public IActionResult Delete(int id)
    {
        return View();
    }

    [HttpPost, ActionName("Delete")]
    public IActionResult Deletea(int id)
    {
        var livro = _context.Livros.Find(id);
        if (livro == null)
        {
            return NotFound();
        }
        _context.Livros.Remove(livro);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
}
