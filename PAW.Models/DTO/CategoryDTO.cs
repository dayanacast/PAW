namespace PAW.Models.DTO;

public class CategoryDTO
{
    public int CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string? Description { get; set; }
    public DateTime? LastModified { get; set; }
    public string? ModifiedBy { get; set; }

    public static CategoryDTO ConvertFrom(Category category)
    {
        return new CategoryDTO
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            Description = category.Description,
            LastModified = category.LastModified,
            ModifiedBy = category.ModifiedBy
        };
    }

    public static Category ConvertTo(CategoryDTO categoryDTO)
    {
        return new Category
        {
            CategoryId = categoryDTO.CategoryId,
            CategoryName = categoryDTO.CategoryName,
            Description = categoryDTO.Description,
            LastModified = categoryDTO.LastModified,
            ModifiedBy = categoryDTO.ModifiedBy
        };
    }
}
