using BLL.Interfaces;
using DAL.Interfaces;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public IEnumerable<Book> GetAllBooks() => _bookRepository.GetAllBooks();

        public Book GetBookById(int id) => _bookRepository.GetBookById(id);

        public void AddBook(Book book)
        {
            _bookRepository.AddBook(book);
            _bookRepository.Save();
        }

        public void UpdateBook(Book book)
        {
            _bookRepository.UpdateBook(book);
            _bookRepository.Save();
        }

        public void DeleteBook(int id)
        {
            _bookRepository.DeleteBook(id);
            _bookRepository.Save();
        }

        public IEnumerable<Book> FilterBooks(string searchTerm) => _bookRepository.FilterBooks(searchTerm);
    }
}
