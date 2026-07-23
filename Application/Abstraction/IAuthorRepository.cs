using System;
using System.Collections.Generic;
using System.Text;
using GettingStarted.Domain;

namespace GettingStarted.Application.Abstraction
{
    public interface IAuthorRepository
    {
        Task<List<Author>> GetAllAsync(CancellationToken cancellationToken);
        Task<Author?> GetByIdAsync(int id, CancellationToken cancellationToken);
    }
}
