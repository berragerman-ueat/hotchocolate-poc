using System;
using System.Collections.Generic;
using System.Text;
using GettingStarted.Application.Abstraction;
using GettingStarted.Domain;

namespace GettingStarted.Application
{
    public class BookService(IBookRepository bookRepository) : IBookService
    {
        private readonly IBookRepository _bookRepository = bookRepository;  

        public async Task<Book> GetBookAsync(int bookId, CancellationToken cancellationToken)
        {
            var book = await _bookRepository.GetBookByIdAsync(bookId, cancellationToken);
            if (book == null)
            {
                throw new Exception($"Book with ID {bookId} not found.");
            }

            return book;
        }

        public async Task<List<Book>> GetBooksByAuthorIdAsync(int authorId, CancellationToken cancellationToken)
        {
            var books = await _bookRepository.GetBooksByAuthorIdAsync(authorId, cancellationToken);
            return books;
        }

        public async Task<List<Book>> GetBooksByAuthorIdsAsync(List<int> authorIds, CancellationToken cancellationToken)
        {
            var books = await _bookRepository.GetBooksByAuthorIdsAsync(authorIds, cancellationToken);
            return books;
        }
    }
}
