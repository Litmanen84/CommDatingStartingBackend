using CommDating.Domain.Models;
using CommDating.DATA.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CommDating.DATA.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly CommDatingDbContext _context;

        public UserRepository(CommDatingDbContext context)
        {
            _context = context;
        }
        public async Task<User> RegisterAsync(User entity)
        {
            try
            {
                await _context.Users.AddAsync(entity);
                await _context.SaveChangesAsync();
                return entity;
            }
            catch (Exception ex)
            {
                // Log the exception (ex) as needed
                throw new Exception("An error occurred while creating the user.", ex);
            }
        }

        //    public async Task<bool> DeleteAsync(int id)
        //    {
        //        try
        //        {
        //            await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        //            var user = await _context.Users.FindAsync(id);
        //            if (user == null)
        //            {
        //                return false; // User not found
        //            }
        //            _context.Users.Remove(user);
        //            await _context.SaveChangesAsync();
        //            return true; // User deleted successfully
        //        }
        //        catch (Exception ex)
        //        {
        //            // Log the exception (ex) as needed
        //            throw new Exception("An error occurred while deleting the user.", ex);
        //        }
        //    }

        //    public async Task<IEnumerable<User>> GetAllAsync()
        //    {
        //        try
        //        {
        //            return await _context.Users.ToListAsync();
        //        }
        //        catch (Exception ex)
        //        {
        //            // Log the exception (ex) as needed
        //            throw new Exception("An error occurred while retrieving all users.", ex);
        //        }
        //    }

        public async Task<User?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.Users.FindAsync(id);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) as needed
                return null; // Return null if an error occurs
            }
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            try
            {
                return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            }
            catch (Exception ex)
            {
                throw new Exception("No user found with the provided email.", ex);
            }
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            try
            {
                return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            }
            catch (Exception ex)
            {
                throw new Exception("No user found with the provided username.", ex);
            }
        }

        //public async Task<bool> UpdateAsync(UpdateFormDTO user)
        //{
        //    if (user == null || user.Id <= 0)
        //        throw new ArgumentException("Invalid user.");

        //    try
        //    {
        //        var targetUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == user.Id);
        //        if (targetUser == null)
        //            throw new Exception("User not found.");

        //        UserMappers.MapUpdateFormDTOToUser(user, targetUser);

        //        await _context.SaveChangesAsync();
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("An error occurred while updating the user.", ex);
        //    }
    }
}
