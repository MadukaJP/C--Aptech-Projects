using Microsoft.Data.Sqlite;
using System.Collections.Generic;
using AvaloniaApplication1.Models;
using System.Diagnostics;

namespace AvaloniaApplication1.Data;

public class BookDatabase
{
    private readonly string connectionString = "Data Source=books.db";

    public BookDatabase()
    {
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = "CREATE TABLE IF NOT EXISTS Books (Id INTEGER PRIMARY KEY AUTOINCREMENT, Title TEXT NOT NULL)";
        command.ExecuteNonQuery();
        Debug.WriteLine("Database initialized");
    }

    public void AddBook(string title)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Books (Title) VALUES ($title)";
        command.Parameters.AddWithValue("$title", title);
        var rowsAffected = command.ExecuteNonQuery();
        Debug.WriteLine($"Book added: {title}, Rows affected: {rowsAffected}");
    }

    public List<Book> GetBooks()
    {
        var books = new List<Book>();
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Title FROM Books ORDER BY Id";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var book = new Book { Id = reader.GetInt32(0), Title = reader.GetString(1) };
            books.Add(book);
            Debug.WriteLine($"Loaded book: ID={book.Id}, Title={book.Title}");
        }
        Debug.WriteLine($"Total books loaded: {books.Count}");
        return books;
    }
}