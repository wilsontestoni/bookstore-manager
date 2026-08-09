using BookstoreManager.Communication.Requests;
using BookstoreManager.Data;
using BookstoreManager.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookstoreManager.Controllers;

public class BooksController : BaseController
{
    [HttpPost]
    [ProducesResponseType(typeof(Book), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(string), StatusCodes.Status409Conflict)]
    public IActionResult Create([FromBody] RequestRegisterBookJson request)
    {
        bool alreadyExist = BookStore.Books.Any(b => b.Title == request.Title && b.Author == request.Author);

        if (double.IsNegative(request.Price)) return BadRequest("Preço não pode ser negativo");
        if (double.IsNegative(request.Stock)) return BadRequest("Estoque não pode ser negativo");
        if (alreadyExist) return Conflict("O livro já foi cadastrado");

        Book book = Book.CreateBook(
            request.Title,
            request.Author,
            request.Genre,
            request.Price,
            request.Stock);

        BookStore.Books.Add(book);


        return Created(string.Empty, book);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<Book>), StatusCodes.Status200OK)]
    public IActionResult GetAllBooks([FromQuery] string? author, [FromQuery] Genre? genre)
    {
        IEnumerable<Book> books = BookStore.Books;

        if (!string.IsNullOrWhiteSpace(author))
            books = books.Where(b => b.Author.Contains(author, StringComparison.OrdinalIgnoreCase));

        if (genre.HasValue)
            books = books.Where(b => b.Genre == genre.Value);

        return Ok(books.ToList());
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Book), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public IActionResult GetBook([FromRoute] Guid id)
    {
        Book? book = BookStore.Books.FirstOrDefault(b => b.Id == id);

        if (book is null) return NotFound("Livro não encontrado");

        return Ok(book);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public IActionResult UpdateBook([FromBody] RequestRegisterBookJson requestBookData, [FromRoute] Guid id)
    {
        Book? book = BookStore.Books.FirstOrDefault(b => b.Id == id);

        if (book is null) return NotFound("Livro não encontrado");
        if (double.IsNegative(requestBookData.Price)) return BadRequest("Preço não pode ser negativo");
        if (double.IsNegative(requestBookData.Stock)) return BadRequest("Estoque não pode ser negativo");

        book.Title = requestBookData.Title;
        book.Author = requestBookData.Author;
        book.Genre = requestBookData.Genre;
        book.Price = requestBookData.Price;
        book.Stock = requestBookData.Stock;
        book.UpdatedAt = DateTime.Now;

        return NoContent();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public IActionResult DeleteBook([FromRoute] Guid id)
    {
        Book? book = BookStore.Books.FirstOrDefault(b => b.Id == id);

        if (book is null) return NotFound("Livro não encontrado");

        BookStore.Books.Remove(book);

        return NoContent();
    }

}
