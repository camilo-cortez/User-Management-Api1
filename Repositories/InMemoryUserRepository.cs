using System.Collections.Concurrent;
using WebApplication1.Models;

namespace WebApplication1.Repositories;

public sealed class InMemoryUserRepository : IUserRepository
{
    private readonly ConcurrentDictionary<System.Guid, User> _store = new();

    public InMemoryUserRepository()
    {
        var u1 = new User { Id = System.Guid.NewGuid(), FirstName = "Alice", LastName = "Smith", Email = "alice@example.com" };
        var u2 = new User { Id = System.Guid.NewGuid(), FirstName = "Bob", LastName = "Johnson", Email = "bob@example.com" };
        _store[u1.Id] = u1;
        _store[u2.Id] = u2;
    }

    public System.Threading.Tasks.Task<IEnumerable<User>> GetAllAsync()
        => System.Threading.Tasks.Task.FromResult<IEnumerable<User>>(_store.Values);

    public System.Threading.Tasks.Task<User?> GetByIdAsync(System.Guid id)
        => System.Threading.Tasks.Task.FromResult(_store.TryGetValue(id, out var user) ? user : null);

    public System.Threading.Tasks.Task<User> CreateAsync(User user)
    {
        _store[user.Id] = user;
        return System.Threading.Tasks.Task.FromResult(user);
    }

    public System.Threading.Tasks.Task<bool> UpdateAsync(User user)
    {
        if (!_store.ContainsKey(user.Id))
            return System.Threading.Tasks.Task.FromResult(false);

        _store[user.Id] = user;
        return System.Threading.Tasks.Task.FromResult(true);
    }

    public System.Threading.Tasks.Task<bool> DeleteAsync(System.Guid id)
    {
        return System.Threading.Tasks.Task.FromResult(_store.TryRemove(id, out _));
    }
}
