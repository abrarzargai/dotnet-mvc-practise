using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;

// Added namespace to match project conventions (was missing before)
namespace MyMvcApp.Controllers;

public class BookController : Controller
{
    public IActionResult Index()
    {
        return View(books);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Book book)
    {
        // Validate model annotations (e.g. [Required], [Range]) before saving
        if (!ModelState.IsValid)
            return View(book);

        // Guard against empty list; Max() throws if called on an empty sequence
        book.Id = books.Count > 0 ? books.Max(x => x.Id) + 1 : 1;
        books.Add(book);

        // nameof() avoids a magic string — rename-safe
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var book = books.FirstOrDefault(b => b.Id == id);
        // Return 404 instead of passing null to the view
        if (book is null)
            return NotFound();

        return View(book);
    }

    // Renamed to DeleteConfirmed to resolve the ambiguity between GET and POST Delete overloads;
    // ActionName("Delete") keeps the route URL as /Book/Delete
    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        // Accept only the id instead of a full Book object — simpler and avoids model binding overhead
        books.RemoveAll(x => x.Id == id);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var book = books.FirstOrDefault(b => b.Id == id);
        // Return 404 instead of passing null to the view
        if (book is null)
            return NotFound();

        return View(book);
    }

    [HttpPost]
    public IActionResult Edit(Book book)
    {
        // Validate before touching the list
        if (!ModelState.IsValid)
            return View(book);

        var existing = books.FirstOrDefault(b => b.Id == book.Id);
        // Guard against the book being deleted between the GET and POST
        if (existing is null)
            return NotFound();

        existing.Name = book.Name;
        existing.Description = book.Description;
        existing.Price = book.Price;

        return RedirectToAction(nameof(Index));
    }

    // In-memory seed data standing in for a real database
    private static List<Book> books =
    [
        new Book { Id = 1, Name = "C# Fundamentals", Description = "Learn C#", Price = 1000 },
        new Book { Id = 2, Name = "ASP.NET Core", Description = "Build Web APIs", Price = 1500 },
    ];
}
