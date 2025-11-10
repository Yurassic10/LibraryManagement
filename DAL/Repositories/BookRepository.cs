using DAL.DbContext;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryDbContext _context;
        public BookRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Book> GetAllBooks() => _context.Books.Include(b=>b.Author).ToList();

        public Book GetBookById(int id) => _context.Books.Find(id);

        public void AddBook(Book book) => _context.Books.Add(book);

        public void UpdateBook(Book book)
        {
            _context.Books.Update(book);
        }

        public void DeleteBook(int id)
        {
            var book = _context.Books.Find(id);
            if (book != null)
            {
                _context.Books.Remove(book);
            }
        }

        public IEnumerable<Book> FilterBooks(string searchTerm)
        {
            return _context.Books
                .Where(b => b.Title.Contains(searchTerm) || b.Author.Name.Contains(searchTerm))
                .ToList();
        }

        public void Save() => _context.SaveChanges();
    }
}

