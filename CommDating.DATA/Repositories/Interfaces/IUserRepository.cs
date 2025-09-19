using CommDating.Domain.Mappers;
using CommDating.Domain.Models;

namespace CommDating.DATA.Repositories.Interfaces
{
    public interface IUserRepository : IRepository<int, User>
    {
        //Task<bool> UpdateAsync(UpdateFormDTO entity);
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByUsernameAsync(string username);
    }
}
