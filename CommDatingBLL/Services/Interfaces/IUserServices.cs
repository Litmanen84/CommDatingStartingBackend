using CommDating.Domain.Mappers;
using CommDating.Domain.Models;

namespace CommDating.BLL.Services.Interfaces
{
    public interface IUserService : IService<int, User>
    {
        //public User GetByUsername(string username);
        Task<User?> GetByEmail(string email);
        Task<User?> Login(string username, string password);
        //public bool UpdatePassword(int id, string newPassowrd);
        //Task<bool> UpdateAsync(UpdateFormDTO entity);
    }
}
