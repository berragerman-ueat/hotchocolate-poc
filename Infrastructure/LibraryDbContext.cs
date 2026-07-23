using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;
using GettingStarted.Infrastructure.EntityTypeConfiguration;
using Microsoft.EntityFrameworkCore;

namespace GettingStarted.Infrastructure
{
    public class LibraryDbContext : DbContext
    {
        public DbSet<Domain.Author> Authors { get; set; }
        public DbSet<Domain.Book> Books { get; set; }

        public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
        : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            new AuthorEntityTypeConfiguration().Configure(modelBuilder.Entity<Domain.Author>());

            new BookEntityTypeConfiguration().Configure(modelBuilder.Entity<Domain.Book>());
        }
    }
}
