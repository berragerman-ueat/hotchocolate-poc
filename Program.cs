using GettingStarted.Application;
using GettingStarted.Application.Abstraction;
using GettingStarted.Infrastructure;
using GettingStarted.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddDbContext<LibraryDbContext>(options =>
//{
//    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
//});

builder.Services.AddDbContextFactory<LibraryDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services
    .AddScoped<IBookRepository, BookRepository>()
                .AddScoped<IBookService, BookService>()
    .AddScoped<IAuthorRepository, AuthorRepository>()
                .AddScoped<IAuthorService, AuthorService>();

builder.AddGraphQL()
    .AddTypes()
       .AddFiltering()
    .AddSorting(); ;//.AddTypes();
                     //.AddType<AuthorType>()
                     //.AddType<BookType>()
                     //.AddQueryType<AuthorQueryType>()
                     //.AddQueryType<BookStoreQueryType>(); // This should be always unique

var app = builder.Build();

app.MapGraphQL();

app.RunWithGraphQLCommands(args);
