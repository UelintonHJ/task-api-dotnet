using System.ComponentModel.DataAnnotations;

public class TaskCreateDto
{
    [Required(ErrorMessage = "Title is required")]
    [MinLength(3, ErrorMessage = "Title must have at least 3 characters")]
    public string Title { get; set; } = string.Empty;
}