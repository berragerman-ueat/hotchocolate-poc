using GettingStarted.Application.Abstraction;

namespace GettingStarted.GraphQl.Types;

public record Author(int Id, string Name, List<Book>? Books = null);

[ObjectType<Book>]
public static partial class BookNode
{
    /// <summary>
    /// Gets the author of a book asynchronously.
    /// It will be called when the Author field is requested in a GraphQL query.
    /// </summary>
    /// <param name="book">The book for which to get the author.</param>
    /// <param name="authorService">The service to retrieve author information.</param>
    /// <param name="bookService">The service to retrieve book information.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The author of the book.</returns>
    public static async Task<Author> GetAuthorAsync(
        [Parent(requires: nameof(Book.Id))] Book book,
        IAuthorService authorService,
        IBookService bookService,
        CancellationToken cancellationToken)
    {
        var bookEntity = await bookService.GetBookAsync(book.Id, cancellationToken);
        var authorEntity = await authorService.GetAuthorByIdAsync(bookEntity.AuthorId, cancellationToken);
        return new Author(authorEntity.Id, authorEntity.Name);
    }
}

//public class AuthorType : ObjectType<Author>
//{
//    protected override void Configure(IObjectTypeDescriptor<Author> descriptor)
//    {
//        descriptor
//            .Field(a => a.Id)
//            .Type<NonNullType<IntType>>()
//            .Resolve(context => {
//                var author = context.Parent<Author>();
//                return author.Id;
//            });

//        descriptor
//            .Field(a => a.Name)
//            .Type<NonNullType<StringType>>()
//            .Resolve(context => {
//                var author = context.Parent<Author>();
//                return author.Name;
//            });

//        descriptor
//            .Field("books")
//            .Type<NonNullType<ListType<NonNullType<BookType>>>>()
//            .Resolve(async (context) =>
//            {
//                var author = context.Parent<Author>();
//                var cancellationToken = context.RequestAborted;
//                var books = await context.Service<IBookRepository>().GetAllBooksAsync(cancellationToken);

//                return books.Where(b => b.AuthorId == author.Id).ToList();
//            });
//    }
//}