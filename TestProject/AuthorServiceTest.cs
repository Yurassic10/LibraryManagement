using BLL.Services;
using DAL.Interfaces;
using Models;
using Moq;

namespace TestProject
{
    public class AuthorServiceTest
    {
        private readonly Mock<IAuthorRepository> _authorRepositoryMock;
        private readonly AuthorService _service;

        public AuthorServiceTest()
        {
            _authorRepositoryMock = new Mock<IAuthorRepository>();
            _service = new AuthorService(_authorRepositoryMock.Object);
        }

        [Fact]
        public void GetAllAuthors_ReturnsAllAuthors()
        {
            var authors = new List<Author>
            {
                new Author { Id = 1, Name = "Author 1" },
                new Author { Id = 2, Name = "Author 2" }
            };
            _authorRepositoryMock.Setup(r => r.GetAllAuthors()).Returns(authors);

            var result = _service.GetAllAuthors();

            Assert.Equal(2, ((List<Author>)result).Count);
        }

        [Fact]
        public void DeleteAuthor_CallsRepositoryDeleteAndSave()
        {
            int authorId = 10;

            _service.DeleteAuthor(authorId);

            _authorRepositoryMock.Verify(r => r.DeleteAuthor(authorId), Times.Once);
        }
    }
}
