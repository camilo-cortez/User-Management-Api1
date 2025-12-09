using WebApplication1.Models;

namespace WebApplication1.Repositories;

public interface IUserRepository
{
    System.Threading.Tasks.Task<IEnumerable<User>> GetAllAsync();
    System.Threading.Tasks.Task<User?> GetByIdAsync(System.Guid id);
    System.Threading.Tasks.Task<User> CreateAsync(User user);
    System.Threading.Tasks.Task<bool> UpdateAsync(User user);
    System.Threading.Tasks.Task<bool> DeleteAsync(System.Guid id);
}
