using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Text;
using GettingStarted.Application.Abstraction;
using GettingStarted.Domain;

namespace GettingStarted.Infrastructure.Repositories
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly LibraryDbContext _db;

        public AuthorRepository(LibraryDbContext dbContext)
        {
            _db = dbContext;
        }

        public Task<List<Author>> GetAllAsync(CancellationToken cancellationToken)
        {
            return _db.Authors.ToListAsync(cancellationToken);
        }

        public async Task<Author?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var author = await _db.Authors.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
            return author;
        }
    }
}
