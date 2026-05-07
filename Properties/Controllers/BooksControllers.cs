using System;
using Domain.Models;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Properties.Controllers;

[ApiController]
[Route("api/books")]
public class BooksControllers
{
    private BooksServices _book = new();
    [HttpGet]
    public async Task<List<Book>> GetAll()
    {
        return await _book.GetAllBooksAsync();
    }
    [HttpPost]
    public async Task<bool> AddBook(Book book)
    {
        return await _book.AddBookAsync(book);
    }
    [HttpGet("{id:int}")]
    public async Task<Book?> GetById(int id)
    {
        return await _book.GetBookByIdAsync(id);
    }
    [HttpDelete("{id:int}")]
    public async Task<bool> DeleteBook(int id)
    {
        return await _book.DeleteBookAsync(id);
    }
    [HttpPatch("{id:int}")]
    public async Task<bool> UpdateBook(int id,Book book)
    {
        return await _book.UpdateBookAsync(book);
    }
    [HttpGet("api/api")]
    public async Task<Book?> PopularBook()
    {
        return await _book.PopularBook();
    }
}
