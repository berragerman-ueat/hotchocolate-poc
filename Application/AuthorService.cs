using GettingStarted.Application.Abstraction;
using GettingStarted.Domain;

namespace GettingStarted.Application
{
    public class AuthorService(IAuthorRepository authorRepository) : IAuthorService
    {
        private readonly IAuthorRepository _authorRepository = authorRepository;

        public async Task<List<Author>> GetAllAuthorsAsync(CancellationToken cancellationToken)
        {
            var authors = await _authorRepository.GetAllAsync(cancellationToken);
            return authors;
        }

        public async Task<Author> GetAuthorByIdAsync(int id, CancellationToken cancellationToken)
        {
            var author = await _authorRepository.GetByIdAsync(id, cancellationToken);
            if (author == null)
            {
                throw new Exception($"Author with ID {id} not found.");
            }

            return author;
        }

    }
}
