using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;
using GettingStarted.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GettingStarted.Infrastructure.EntityTypeConfiguration
{
    public class BookEntityTypeConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(b => b.Id)
                .IsRequired();

            builder
                .Property(b => b.Title)
                .IsRequired();

            builder.HasData(
                    new Book { Id = 1, Title = "Harry Potter and the Sorcerer's Stone", AuthorId = 1 },
                    new Book { Id = 2, Title = "Harry Potter and the Chamber of Secrets", AuthorId = 1 },
                    new Book { Id = 3, Title = "Harry Potter and the Prisoner of Azkaban", AuthorId = 1 },
                    new Book { Id = 4, Title = "A Game of Thrones", AuthorId = 2 },
                    new Book { Id = 5, Title = "A Clash of Kings", AuthorId = 2 },
                    new Book { Id = 6, Title = "A Storm of Swords", AuthorId = 2 },
                    new Book { Id = 7, Title = "The Hobbit", AuthorId = 3 },
                    new Book { Id = 8, Title = "The Fellowship of the Ring", AuthorId = 3 },
                    new Book { Id = 9, Title = "The Two Towers", AuthorId = 3 },
                    new Book { Id = 10, Title = "The Return of the King", AuthorId = 3 }
            );
        }
    }
}
