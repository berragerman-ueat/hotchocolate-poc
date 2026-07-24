using GettingStarted.Application.Abstraction;
using GettingStarted.Domain;
using GettingStarted.Infrastructure;
using GreenDonut.Data;  
using HotChocolate.Types.Pagination;
using Microsoft.EntityFrameworkCore;

namespace GettingStarted.GraphQl.Types.QueryTypes
{
    [QueryType]
    public static partial class Query
    {
        [UseFiltering]
        [UseSorting]
        public static Task<List<Domain.Book>> GetBooksAsync(
            QueryContext<Domain.Book> query,
            IBookRepository bookRepository,
            CancellationToken ct)
        {
            return bookRepository.GetBooksQuery().With(query).ToListAsync(ct);
        
            //if (query.Predicate != null) {
            //    booksQuery = booksQuery.Where(query.Predicate);
            //}

            //if (query.Selector != null)
            //{
            //    booksQuery = booksQuery.Select(query.Selector);
            //}

            //if (query.Sorting != null)
            //{
            //    booksQuery = booksQuery.OrderBy(query.Sorting);
            //}
            
            //return await booksQuery.ToListAsync(ct);
        }

        [UseFiltering]
        [UseSorting]
        public static async Task<PageConnection<Domain.Book>> GetBooksPagedAsync(
           PagingArguments pagingArgs,
           QueryContext<Domain.Book> query,
           IBookRepository bookRepository,
           CancellationToken ct)
        {
            var books = await bookRepository.GetBooksQuery().With(query).ToPageAsync(pagingArgs, ct);
            return books;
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
