namespace PAW.Models.DTO;

public class UserRoleDTO
{
    public decimal? Id { get; set; }
    public decimal? RoldId { get; set; }
    public decimal? UserId { get; set; }

    public static UserRoleDTO ConvertFrom(UserRole userRole)
    {
        return new UserRoleDTO
        {
            Id = userRole.Id,
            RoldId = userRole.RoldId,
            UserId = userRole.UserId
        };
    }

    public static UserRole ConvertTo(UserRoleDTO userRoleDTO)
    {
        return new UserRole
        {
            Id = userRoleDTO.Id,
            RoldId = userRoleDTO.RoldId,
            UserId = userRoleDTO.UserId
        };
    }
}
