using System;
using System.Collections.Generic;
using System.Text;

namespace GettingStarted.Application.Abstraction
{
    public interface IAuthorService
    {
        Task<Domain.Author> GetAuthorByIdAsync(int id, CancellationToken cancellationToken);
        Task<List<Domain.Author>> GetAllAuthorsAsync(CancellationToken cancellationToken);
    }
}
