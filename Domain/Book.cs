using System;
using System.Collections.Generic;
using System.Text;

namespace GettingStarted.Domain
{
    public class Book
    {
        public int Id { get; init; }
        public required string Title { get; init; }
        public int AuthorId { get; init; }

        public virtual Author? Author { get; init; }
        public Book()
        {

        }
    }
}
