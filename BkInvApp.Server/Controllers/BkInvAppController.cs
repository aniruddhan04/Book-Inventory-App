using BkInvAppCore.DTOs;
using BkInvAppCore.Interfaces;
using BkInvAppCore.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace BkInvApp.Server.Controllers;

[ApiController]
[Route("api/books")]
public class BkInvApController(ILogger<BkInvApController> logger, IBkInvAppService bkInvAppService) : ControllerBase
{
    private readonly ILogger<BkInvApController> _logger = logger;
    private readonly IBkInvAppService _bkInvAppService = bkInvAppService;

    [HttpPost]
    public async Task<IActionResult> AddBook([FromBody] CreateBookDTO bookDto)
    {
        try
        {
            var book = new Book
            {
                Title = bookDto.Title,
                Author = bookDto.Author,
                Genre = bookDto.Genre,
                PublicationDate = bookDto.PublicationDate,
                ISBN = bookDto.ISBN
            };

            await _bkInvAppService.AddBook(book);
            return Ok(book);

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding book");
            return BadRequest(ex);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAllBooks()
    {
        try
        {
            var books = await _bkInvAppService.GetAllBooks();
            return Ok(books);

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving books");
            return BadRequest(ex);
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetBookById(int id)
    {
        try
        {
            var book = await _bkInvAppService.GetBookById(id);
            if (book== null)
            {
                return NotFound("Book not found");
            }
            return Ok(book);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving book");
            return BadRequest(ex);
        }
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchBooks([FromQuery] BookSearchDTO filters)
    {
        try
        {
            var books = await _bkInvAppService.SearchBooks(filters);
          
            return Ok(books);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching books");
            return BadRequest(ex);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        try
        {
            var deleted = await _bkInvAppService.DeleteBook(id);
            if (!deleted)
            {
                return NotFound("No book to delete");
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting books");
            return BadRequest(ex);
        }
    }

    [HttpGet("export")]
    public async Task<IActionResult> Export()
    {
        try
        {            
            var books = await _bkInvAppService.GetAllBooks();

            var csv = new StringBuilder();
            csv.AppendLine("Id,Title,Author,Genre,PublicationDate,ISBN");
            foreach (var book in books)
            {
                csv.AppendLine(
                    $"{book.Id}," +
                    $"\"{book.Title}\"," +
                    $"\"{book.Author}\"," +
                    $"\"{book.Genre}\"," +
                    $"{book.PublicationDate:yyyy-MM-dd}," +
                    $"\"{book.ISBN}\""
                );
            }
            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes,"text/csv","BookRecords.csv");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error exporting books to CSV.");
            return BadRequest(ex);
        }
    }
}
