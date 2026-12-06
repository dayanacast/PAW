namespace PAW.Models.DTO;

public class UserActionDTO
{
    public decimal? Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }

    public static UserActionDTO ConvertFrom(UserAction userAction)
    {
        return new UserActionDTO
        {
            Id = userAction.Id,
            Name = userAction.Name,
            Description = userAction.Description
        };
    }

    public static UserAction ConvertTo(UserActionDTO userActionDTO)
    {
        return new UserAction
        {
            Id = userActionDTO.Id,
            Name = userActionDTO.Name,
            Description = userActionDTO.Description
        };
    }
}
