using BLL.Services;
using DAL.Interfaces;
using Models;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject
{
    public class BookServiceTest
    {
        private readonly Mock<IBookRepository> _mockRepo;
        private readonly BookService _service;

        public BookServiceTest()
        {
            _mockRepo = new Mock<IBookRepository>();
            _service = new BookService(_mockRepo.Object);
        }

        [Fact]
        public void GetAllBooks_ReturnsAllBooks()
        {
            // Arrange
            var books = new List<Book>
            {
                new Book { Id = 1, Title = "Book 1" },
                new Book { Id = 2, Title = "Book 2" }
            };
            _mockRepo.Setup(r => r.GetAllBooks()).Returns(books);

            // Act
            var result = _service.GetAllBooks();

            // Assert
            Assert.Equal(2, ((List<Book>)result).Count);
        }


        [Fact]
        public void AddBook_CallsRepositoryAddAndSave()
        {
            var book = new Book { Id = 3, Title = "New Book" };

            _service.AddBook(book);

            _mockRepo.Verify(r => r.AddBook(book), Times.Once);
            _mockRepo.Verify(r => r.Save(), Times.Once);
        }
    }
}
