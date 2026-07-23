using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;
using GettingStarted.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GettingStarted.Infrastructure.EntityTypeConfiguration
{
    public class AuthorEntityTypeConfiguration : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {
            builder.HasKey(x => x.Id);

            builder
                .Property(a => a.Id)
                .IsRequired();

            builder
                .Property(a => a.Name)
                .IsRequired();

            builder.HasMany(a => a.Books)
                .WithOne(b => b.Author)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new Author
                {
                    Id = 1,
                    Name = "J.K. Rowling"
                },
                new Author
                {
                    Id = 2,
                    Name = "George R.R. Martin"
                },
                new Author
                {
                    Id = 3,
                    Name = "J.R.R. Tolkien"
                }
            );
        }
    }
}
