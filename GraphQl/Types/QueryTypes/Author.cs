using System;
using System.Collections.Generic;
using System.Text;
using GettingStarted.Application.Abstraction;

namespace GettingStarted.GraphQl.Types.QueryTypes
{
    [QueryType]
    public static partial class Query
    {
        public static async Task<List<Domain.Author>> GetAuthors(IAuthorService authorService, CancellationToken ct)
        {
            var authors = await authorService.GetAllAuthorsAsync(ct);
            return authors;//.Select(a => new Author(a.Id, a.Name)).ToList();
        }

    }

    //// Root Type
    //public class AuthorQueryResolver // The Resolver itself
    //{
    //    public async Task<Author> GetAuthorAsync(int id, IAuthorRepository authorRepository, CancellationToken cancellationToken)
    //    {
    //        return await authorRepository.GetAuthorByIdAsync(id, cancellationToken);
    //    }

    //    public async Task<List<Author>> GetAuthorsAsync(IAuthorRepository authorRepository, CancellationToken cancellationToken)
    //    {
    //        return await authorRepository.GetAllAuthorsAsync(cancellationToken);
    //    }
    //}

    //public class AddAuthorQueryDescriptor
    //{
    //    public AddAuthorQueryDescriptor(IObjectTypeDescriptor descriptor)
    //    {
    //        // Add the "authors" query
    //        descriptor
    //            .Field("authors")
    //            .Type<NonNullType<ListType<NonNullType<AuthorType>>>>()
    //            .Resolve(context =>
    //            {
    //                CancellationToken ct = context.RequestAborted;
    //                var authorRepository = context.Service<IAuthorRepository>();
    //                return new AuthorQueryResolver().GetAuthorsAsync(authorRepository, ct);
    //            });

    //        // Add the "author" query with an argument for the author ID
    //        descriptor
    //            .Field("author")
    //            .Argument("id", a => a.Type<NonNullType<IntType>>())
    //            .Type<NonNullType<AuthorType>>()
    //            .Resolve(context =>
    //            {
    //                CancellationToken ct = context.RequestAborted;
    //                var id = context.ArgumentValue<int>("id");
    //                var authorRepository = context.Service<IAuthorRepository>();
    //                return new AuthorQueryResolver().GetAuthorAsync(id, authorRepository, ct);
    //            });
    //    }
    //}
}

