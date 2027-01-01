using BkInvAppCore.DTOs;
using BkInvAppCore.Models;

namespace BkInvAppCore.Interfaces;

public interface IBkInvAppService
{
    Task AddBook(Book book);
    Task<List<Book>> GetAllBooks();
    Task<Book?> GetBookById(int id);
    Task<List<Book>> SearchBooks(BookSearchDTO filters);
    Task<bool> DeleteBook(int id);
}

