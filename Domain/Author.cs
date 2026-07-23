using System;
using System.Collections.Generic;
using System.Text;

namespace GettingStarted.Domain
{
    public class Author
    {

        public int Id { get; init; }

        public required string Name { get; init; }

        public virtual ICollection<Book> Books { get; init; } = new List<Book>();
    }
}
