using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

using GettingStarted.Application.Abstraction;
using GettingStarted.Domain;
using Microsoft.EntityFrameworkCore;

namespace GettingStarted.Infrastructure.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryDbContext _db;

        public BookRepository(LibraryDbContext dbContext)
        {
            _db = dbContext;
        }

        public async Task<Book?> GetBookByIdAsync(int bookId, CancellationToken cancellationToken)
        {
            var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == bookId, cancellationToken);
            return book;
        }

        public IQueryable<Book> GetBooksQuery()
        {
            var query = _db.Books.AsQueryable();

            return query;
        }

        public async Task<List<Book>> GetBooksByAuthorIdAsync(int authorId, CancellationToken cancellationToken)
        {
            var books = await _db.Books.Where(b => b.AuthorId == authorId).ToListAsync(cancellationToken);
            return books;
        }

        public async Task<List<Book>> GetBooksByAuthorIdsAsync(List<int> authorIds, CancellationToken cancellationToken)
        {
            var books = await _db.Books.Where(b => authorIds.Contains(b.AuthorId)).ToListAsync(cancellationToken);
            return books;
        }
    }
}
