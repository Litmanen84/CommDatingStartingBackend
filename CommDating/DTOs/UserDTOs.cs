namespace CommDating.API.DTOs
{
    public class GetAllDTO
    {        
        public int Id { get; set; } = 0;
        public string Username { get; set; } = string.Empty;
        public int Age { get; set; } = 0;
        public int CommunismLevel { get; set; } = 0;
        public string? CommunismType { get; set; } = null;
    }    
}
