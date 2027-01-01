using BkInvAppCore.DTOs;
using BkInvAppCore.Interfaces;
using BkInvAppCore.Models;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using System.Text;

namespace BkInvAppInfrastructure.Services;

public class BkInvAppService(IConfiguration configuration) : IBkInvAppService
{
    private readonly string _connectionString = configuration.GetConnectionString("BookDatabase")
            ?? throw new InvalidOperationException("Database connection not established");

    public async Task AddBook(Book book)
    {
        const string query = 
            @"insert into inventory (Title, Author, Genre, Publication_Date, ISBN)
              values (@Title, @Author, @Genre, @PublicationDate, @ISBN)";

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand(query, connection);

        command.Parameters.AddWithValue("@Title", book.Title);
        command.Parameters.AddWithValue("@Author", book.Author);
        command.Parameters.AddWithValue("@Genre", book.Genre);
        command.Parameters.AddWithValue("@PublicationDate", book.PublicationDate);
        command.Parameters.AddWithValue("@ISBN", book.ISBN);

        await command.ExecuteNonQueryAsync();
        book.Id = (int)command.LastInsertedId;
    }
    public async Task<List<Book>> GetAllBooks()
    {
        const string query = "select * from inventory";

        var books = new List<Book>();

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand(query, connection);

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            books.Add(MapBook(reader));
        }
        return books;
    }
    public async Task<Book?> GetBookById(int id)
    {
        const string query = @"select * from inventory where Entry_ID = @Id";
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand(query, connection);

        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapBook(reader);
        }

        return null;
    }
    public async Task<List<Book>> SearchBooks(BookSearchDTO filters)
    {
        var query = new StringBuilder("select * from inventory where 1=1");

        var books = new List<Book>();

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand();
        command.Connection = connection;

        if (!string.IsNullOrWhiteSpace(filters.Title)) {
            query.Append(" and Title like @Title");
            command.Parameters.AddWithValue(
                "@Title", $"%{filters.Title}%");
        }
        if (!string.IsNullOrWhiteSpace(filters.Author))
        {
            query.Append(" and Author like @Author");
            command.Parameters.AddWithValue(
                "@Author", $"%{filters.Author}%");
        }
        if (!string.IsNullOrWhiteSpace(filters.Genre))
        {
            query.Append(" and Genre like @Genre");
            command.Parameters.AddWithValue(
                "@Genre", $"%{filters.Genre}%");
        }
        if (filters.PublicationDate.HasValue)
        {
            query.Append(" AND Publication_Date = @PublicationDate");
            command.Parameters.AddWithValue(
                "@PublicationDate", filters.PublicationDate.Value.Date);
        }
        if (!string.IsNullOrWhiteSpace(filters.ISBN))
        {
            query.Append(" and ISBN like @ISBN");
            command.Parameters.AddWithValue(
                "@ISBN", $"%{filters.ISBN}%");
        }

        command.CommandText = query.ToString();

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            books.Add(MapBook(reader));
        }
        return books;
    }
    public async Task<bool> DeleteBook(int id)
    {
        const string query = @"delete from inventory where Entry_ID = @Id";
        
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand(query, connection);

        command.Parameters.AddWithValue("@Id", id);
        
        int rowCount = await command.ExecuteNonQueryAsync();   
        return rowCount > 0;
    }
    private static Book MapBook(MySqlDataReader reader)
    {
        return new Book
        {
            Id = reader.GetInt32("Entry_ID"),
            Title = reader.GetString("Title"),
            Author = reader.GetString("Author"),
            Genre = reader.GetString("Genre"),
            PublicationDate = reader.GetDateTime("Publication_date"),
            ISBN = reader.GetString("ISBN")
        };
    }
}
