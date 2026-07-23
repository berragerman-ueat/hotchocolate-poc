using GettingStarted.Application.Abstraction;
using GettingStarted.Domain;
using GettingStarted.GraphQl.DataLoaders;

namespace GettingStarted.GraphQl.Types;

//public record Author(int Id, string Name, List<Book>? Books = null);

[ObjectType<Domain.Author>]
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

        return books.ToList();//.Select(book => new Book(book.Id, book.Title)).ToList();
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