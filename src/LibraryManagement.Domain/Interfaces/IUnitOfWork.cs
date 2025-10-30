using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Domain.Interfaces;

public interface IUnitOfWork : IAsyncDisposable
{
    IRepository<Book> Books { get; }
    IRepository<Author> Authors { get; }
    IRepository<Student> Students { get; }
    IRepository<Class> Classes { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}


