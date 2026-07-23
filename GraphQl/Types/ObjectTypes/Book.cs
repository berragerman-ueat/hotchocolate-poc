using GettingStarted.Application.Abstraction;
using GettingStarted.GraphQl.DataLoaders;
using GettingStarted.Infrastructure;
using GreenDonut.Data;
using Microsoft.EntityFrameworkCore;

namespace GettingStarted.GraphQl.Types;

//public record Book(int Id, string Title, Author? Author = null);

[ObjectType<Domain.Book>]
public static partial class BookNode
{
    static partial void Configure(IObjectTypeDescriptor<Domain.Book> descriptor)
    {
        descriptor.Ignore(b => b.AuthorId);
    }

    /// <summary>
    /// Gets the author of a book asynchronously.
    /// It will be called when the Author field is requested in a GraphQL query.
    /// </summary>
    /// <param name="book">The book for which to get the author.</param>
    /// <param name="authorService">The service to retrieve author information.</param>
    /// <param name="bookService">The service to retrieve book information.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The author of the book.</returns>
    public static async Task<Domain.Author> GetAuthorAsync(
        [Parent(requires: nameof(Domain.Book.Id))] Domain.Book book,
        //IAuthorService authorService,
        //IBookService bookService,
        QueryContext<Domain.Author> query,
        IDbContextFactory<LibraryDbContext> dbContextFactory,
        CancellationToken cancellationToken)
    {
        //var bookEntity = await bookService.GetBookAsync(book.Id, cancellationToken);
        //var authorEntity = await authorService.GetAuthorByIdAsync(bookEntity.AuthorId, cancellationToken);
        await using var libraryDbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var authorEntity = await libraryDbContext.Authors.Select(query.Selector).FirstOrDefaultAsync(cancellationToken);

        if (authorEntity == null)
        {
            throw new Exception($"Author with ID {book.AuthorId} not found.");
        }
        return authorEntity;
        //return new Author(authorEntity.Id, authorEntity.Name);
    }
}

////public class BookType : ObjectType<Book>
////{
////    protected override void Configure(IObjectTypeDescriptor<Book> descriptor)
////    {
////        descriptor
////            .Field(b => b.Id)
////            .Type<NonNullType<IntType>>()
////            .Resolve(context => { 
////                var book = context.Parent<Book>();
////                return book.Id;
////            });

////        descriptor
////            .Field(b => b.Title)
////            .Type<NonNullType<StringType>>()
////            .Resolve(context => { 
////                var book = context.Parent<Book>();
////                return book.Title;
////            });

////        descriptor
////            .Field("author")
////            .Type<NonNullType<AuthorType>>()
////            .Resolve(async context => { 
////                var book = context.Parent<Book>();
////                var cancellationToken = context.RequestAborted;
////                var authorRepository = context.Service<IAuthorRepository>();
////                var author = await authorRepository.GetAuthorByIdAsync(book.AuthorId, cancellationToken);

////                return author;
////            });

////        //descriptor
////        //    .Field(b => b.Author)
////        //    .Type<NonNullType<AuthorType>>()
////        //    .Resolve(context => {
////        //        var book = context.Parent<Book>();
////        //        return book.Author;
////        //    });
////    }
////}



////public interface IBookRepository
////{
////    Task<Book> GetBookByIdAsync(int id, CancellationToken cancellationToken);
////    Task<List<Book>> GetAllBooksAsync(CancellationToken cancellationToken);
////}

////public class BookRepository : IBookRepository
////{
////    private readonly List<Book> _books = new List<Book>
////    {
////        new Book(1, "C# in Depth", 1),
////        new Book(2, "Effective C#", 2),
////        new Book(3, "Pro C# 7", 3)
////    };
////    public async Task<Book> GetBookByIdAsync(int id, CancellationToken cancellationToken)
////    {
////        cancellationToken.ThrowIfCancellationRequested();
////        await Task.Delay(100, cancellationToken); // Simulate async operation

////        var book = _books.FirstOrDefault(b => b.Id == id);

////        if (book == null)
////        {
////            throw new Exception($"Book with ID {id} not found.");
////        }

////        return book;
////    }

////    public Task<List<Book>> GetAllBooksAsync(CancellationToken cancellationToken)
////    {
////        cancellationToken.ThrowIfCancellationRequested();
////        return Task.FromResult(_books);
////    }
////}
