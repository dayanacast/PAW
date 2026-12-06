namespace PAW.Models.DTO;

public class PawTaskDTO
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? Status { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? LastModified { get; set; }
    public string? ModifiedBy { get; set; }

    public static PawTaskDTO ConvertFrom(PawTask pawTask)
    {
        return new PawTaskDTO
        {
            Id = pawTask.Id,
            Name = pawTask.Name,
            Description = pawTask.Description,
            Status = pawTask.Status,
            DueDate = pawTask.DueDate,
            CreatedAt = pawTask.CreatedAt,
            LastModified = pawTask.LastModified,
            ModifiedBy = pawTask.ModifiedBy
        };
    }

    public static PawTask ConvertTo(PawTaskDTO pawTaskDTO)
    {
        return new PawTask
        {
            Id = pawTaskDTO.Id,
            Name = pawTaskDTO.Name,
            Description = pawTaskDTO.Description,
            Status = pawTaskDTO.Status,
            DueDate = pawTaskDTO.DueDate,
            CreatedAt = pawTaskDTO.CreatedAt,
            LastModified = pawTaskDTO.LastModified,
            ModifiedBy = pawTaskDTO.ModifiedBy
        };
    }
}
