using System;
using System.Collections.Generic;
using System.Text;
using GettingStarted.Application.Abstraction;

namespace GettingStarted.GraphQl.Types.QueryTypes
{
    [QueryType]
    public static partial class Query
    {
        public static async Task<List<Book>> GetBooks(int authorId, IBookService bookService, CancellationToken ct)
        {
            var bookEntity = await bookService.GetBooksByAuthorIdAsync(authorId, ct);
            return bookEntity.Select(b => new Book(b.Id, b.Title)).ToList();
        }
    }

    ////// Root Type
    ////public class BookQueryResolver
    ////{
    ////    public async Task<Book> GetBookAsync(int id, IBookRepository bookRepository, CancellationToken cancellationToken)
    ////    {
    ////        return await bookRepository.GetBookByIdAsync(id, cancellationToken);
    ////    }

    ////    public async Task<List<Book>> GetBooksAsync(IBookRepository bookRepository, CancellationToken cancellationToken)
    ////    {
    ////        return await bookRepository.GetAllBooksAsync(cancellationToken);
    ////    }
    ////}

    ////public class AddBookQueryDescriptor
    ////{
    ////    public AddBookQueryDescriptor(IObjectTypeDescriptor descriptor)
    ////    {
    ////        descriptor
    ////            .Field("books")
    ////            .Type<NonNullType<ListType<NonNullType<BookType>>>>()
    ////            .Resolve(context =>
    ////            {
    ////                CancellationToken ct = context.RequestAborted;
    ////                var bookRepository = context.Service<IBookRepository>();

    ////                return new BookQueryResolver().GetBooksAsync(bookRepository, ct);
    ////            });

    ////        descriptor
    ////            .Field("book")
    ////            .Argument("id", a => a.Type<NonNullType<IntType>>())
    ////            .Type<NonNullType<BookType>>()
    ////            .Resolve(context => {
    ////                CancellationToken ct = context.RequestAborted;
    ////                var id = context.ArgumentValue<int>("id");
    ////                var bookRepository = context.Service<IBookRepository>();

    ////                return new BookQueryResolver().GetBookAsync(id, bookRepository, ct);
    ////            });
    ////    }
    ////}
}
