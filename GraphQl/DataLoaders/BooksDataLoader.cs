using GettingStarted.Application.Abstraction;
using GettingStarted.GraphQl.Types;

namespace GettingStarted.GraphQl.DataLoaders
{
    internal static class BooksDataLoaders
    {
        [DataLoader]
        public static async Task<Dictionary<int, Domain.Book[]>> GetBooksByAuthorIdAsync(
            IReadOnlyList<int> authorIds,
            IBookService bookService,
            CancellationToken ct)
        {
            var books = await bookService.GetBooksByAuthorIdsAsync(authorIds.ToList(), ct);
            return books
                .GroupBy(b => b.AuthorId)
                .Select(g => new { g.Key, Items = g/*.Select(b => new Book(b.Id, b.Title))*/.ToArray() })
                .ToDictionary(g => g.Key, g => g.Items);
        }

    }
}
