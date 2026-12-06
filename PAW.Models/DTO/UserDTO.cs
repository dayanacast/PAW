namespace PAW.Models.DTO;

public class UserDTO
{
    public int UserId { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; }
    public int? RoleId { get; set; }
    public bool? IsActive { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? LastModified { get; set; }
    public string? ModifiedBy { get; set; }
    public string? LastModifiedBy { get; set; }

    public static UserDTO ConvertFrom(User user)
    {
        return new UserDTO
        {
            UserId = user.UserId,
            Username = user.Username,
            Email = user.Email,
            RoleId = user.RoleId,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            LastModified = user.LastModified,
            ModifiedBy = user.ModifiedBy,
            LastModifiedBy = user.LastModifiedBy
        };
    }

    public static User ConvertTo(UserDTO userDTO)
    {
        return new User
        {
            UserId = userDTO.UserId,
            Username = userDTO.Username,
            Email = userDTO.Email,
            RoleId = userDTO.RoleId,
            IsActive = userDTO.IsActive,
            CreatedAt = userDTO.CreatedAt,
            LastModified = userDTO.LastModified,
            ModifiedBy = userDTO.ModifiedBy,
            LastModifiedBy = userDTO.LastModifiedBy
        };
    }
}
