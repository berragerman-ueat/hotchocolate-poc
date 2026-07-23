using System;
using System.Collections.Generic;
using System.Text;

namespace GettingStarted.Application.Abstraction
{
    public interface IBookService
    {
        Task<List<Domain.Book>> GetBooksByAuthorIdAsync(int authorId, CancellationToken cancellationToken);

        Task<List<Domain.Book>> GetBooksByAuthorIdsAsync(List<int> authorIds, CancellationToken cancellationToken);
        Task<Domain.Book> GetBookAsync(int bookId, CancellationToken cancellationToken);
        //Task<List<Domain.Book>> GetBooksAsync(IList<int> bookIds, CancellationToken cancellationToken);
        //Task<List<Domain.Book>> GetBooksByAuthorIdsAsync(List<int> authorIds, CancellationToken cancellationToken);
    }
}
