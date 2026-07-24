using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using GettingStarted.Domain;

namespace GettingStarted.Application.Abstraction
{
    public interface IBookRepository
    {
        Task<Book?> GetBookByIdAsync(int bookId, CancellationToken cancellationToken);
        Task<List<Book>> GetBooksByAuthorIdAsync(int authorId, CancellationToken cancellationToken);
        Task<List<Book>> GetBooksByAuthorIdsAsync(List<int> authorIds, CancellationToken cancellationToken);

        IQueryable<Book> GetBooksQuery();
    }
}
