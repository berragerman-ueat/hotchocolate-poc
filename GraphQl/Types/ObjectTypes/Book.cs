using GettingStarted.GraphQl.DataLoaders;

namespace GettingStarted.GraphQl.Types;

public record Book(int Id, string Title, Author? Author = null);

[ObjectType<Author>]
public static partial class AuthorNode
{
    /// <summary>
    /// Gets the list of books for a given author using the provided data loader.
    /// It will be called when the Books field is requested in a GraphQL query.
    /// </summary>
    /// <param name="author">The author for which to get the books.</param>
    /// <param name="booksByAuthorIdDataLoader">The data loader to retrieve books by author ID.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The list of books for the given author.</returns>
    /// <exception cref="Exception"></exception>
    public static async Task<List<Book>> GetBooksAsync(
        [Parent(requires: nameof(Author.Id))] Author author,
        IBooksByAuthorIdDataLoader booksByAuthorIdDataLoader,
        CancellationToken cancellationToken)
    {
        var books = await booksByAuthorIdDataLoader.LoadAsync(author.Id, cancellationToken);

        if (books == null)
        {
            throw new Exception($"No books found for author with ID {author.Id}.");
        }

        return books.Select(book => new Book(book.Id, book.Title)).ToList();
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
