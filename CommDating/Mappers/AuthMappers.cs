using CommDating.API.DTOs;
using CommDating.Domain.Models;

namespace CommDating.API.Mappers
{
    public class AuthMappers
    {
        public static User ToEntity(RegisterFormDTO dto)
        {
            return new User
            {
                Username = dto.Username,
                Email = dto.Email,
                Password = dto.Password,
                BirthDate = dto.BirthDate,
                CommunismLevel = dto.CommunismLevel,
                CommunismType = dto.CommunismType
            };
        }
    }
}
