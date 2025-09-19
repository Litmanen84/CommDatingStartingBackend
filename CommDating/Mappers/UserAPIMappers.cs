using CommDating.API.DTOs;
using CommDating.DATA.Repositories.Interfaces;
using CommDating.Domain.Models;

namespace CommDating.API.Mappers
{
    public class UserAPIMappers
    {
        //    public static async Task<User> FromFormToDTO(UpdateFormDTO dto, IUserRepository userRepository)
        //    {
        //        if (dto == null)
        //            throw new ArgumentNullException(nameof(dto), "DTO cannot be null");

        //        if (dto.Id <= 0)
        //            throw new ArgumentException("Invalid user ID provided for update.", nameof(dto.Id));

        //        var updateUser = new User
        //        {
        //            Id = dto.Id
        //        };

        //        if (!string.IsNullOrWhiteSpace(dto.Username))
        //            updateUser.Username = dto.Username;

        //        if (!string.IsNullOrWhiteSpace(dto.Email))
        //            updateUser.Email = dto.Email;

        //        User? oldUser = await userRepository.GetByIdAsync(dto.Id);
        //        if (oldUser == null)
        //            throw new Exception("User not found.");

        //        updateUser.Password = oldUser.Password;

        //        if (!string.IsNullOrWhiteSpace(dto.Description))
        //            updateUser.Description = dto.Description;

        //        if (dto.BirthDate.HasValue)
        //            updateUser.BirthDate = dto.BirthDate.Value;

        //        if (dto.CommunismLevel.HasValue)
        //            updateUser.CommunismLevel = dto.CommunismLevel.Value;

        //        if (!string.IsNullOrWhiteSpace(dto.CommunismType))
        //            updateUser.CommunismType = dto.CommunismType;

        //        return updateUser;
        //    }

        //    public static GetAllDTO GetAllToDTO(User user)
        //    {
        //        return new GetAllDTO
        //        {
        //            Id = user.Id,
        //            Username = user.Username,
        //            Age = CalculateAge(user.BirthDate),
        //            CommunismLevel = user.CommunismLevel,
        //            CommunismType = user.CommunismType
        //        };
        //    }

        //    private static int CalculateAge(DateOnly birthdate)
        //    {
        //        var today = DateOnly.FromDateTime(DateTime.Today);
        //        int age = today.Year - birthdate.Year;
        //        if (birthdate > today.AddYears(-age)) age--;
        //        return age;
        //    }
    }
}
