using CommDating.BLL.Exceptions;
using CommDating.BLL.Services.Interfaces;
using CommDating.DATA.Repositories.Interfaces;
using CommDating.Domain.Models;
using Isopoh.Cryptography.Argon2;
using MiniMarket.BLL.CustomExceptions;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace CommDating.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> RegisterAsync(User user)
        {
            User? existingUser = await _userRepository.GetByEmailAsync(user.Email);
            if (existingUser is not null)
            {
                throw new Exception("Email is already taken.");
            }

            existingUser = await _userRepository.GetByUsernameAsync(user.Username);
            if (existingUser is not null)
            {
                throw new Exception("Username is already taken.");
            }

            var hash = Argon2.Hash(user.Password);
            user.Password = hash;
            return await _userRepository.RegisterAsync(user);
        }

        public async Task<User?> Login(string username, string password)
        {
            User? user = await _userRepository.GetByUsernameAsync(username);

            if (user is null || !Argon2.Verify(user.Password, password))
            {
                throw new InvalidLoginException("Invalid username or password.");
            }

            return user;
        }
        public async Task<User?> GetByEmail(string email)
        {
            return await _userRepository.GetByEmailAsync(email);
        }
        

        //    public async Task<bool> DeleteAsync(int id)
        //    {
        //        User? user = await _userRepository.GetByIdAsync(id);
        //        if (user == null)
        //        {
        //            throw new NotFoundException();
        //        }
        //        return await _userRepository.DeleteAsync(user.Id);
        //    }

        //    public async Task<IEnumerable<User>> GetAllAsync()
        //    {
        //        return await _userRepository.GetAllAsync();
        //    }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        

        //    public async Task<bool> UpdateAsync(UpdateFormDTO user)
        //    {
        //        if (user == null || user.Id <= 0)
        //            throw new ArgumentException("Invalid user data provided for update.");

        //        try
        //        {
        //            var existingUser = await _userRepository.GetByIdAsync(user.Id);
        //            if (existingUser == null)
        //                throw new NotFoundException($"User with ID {user.Id} not found.");

        //            var updatedUser = await _userRepository.UpdateAsync(user);
        //            return updatedUser;
        //        }
        //        catch (Exception ex)
        //        {
        //            throw new Exception("An error occurred while updating the user.", ex);
        //        }
        //    }
    }
}
