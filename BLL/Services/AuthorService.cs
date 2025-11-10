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
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _authorRepository;
        public AuthorService(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        public IEnumerable<Author> GetAllAuthors() => _authorRepository.GetAllAuthors();

        public void AddAuthor(Author author)
        {
            _authorRepository.AddAuthor(author);
            _authorRepository.Save();
        }

        public void DeleteAuthor(int id)
        {
            _authorRepository.DeleteAuthor(id);
            _authorRepository.Save();
        }
    }
}
