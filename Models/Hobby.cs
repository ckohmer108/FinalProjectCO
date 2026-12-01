using System.ComponentModel.DataAnnotations;

namespace FinalProject.Models;

public class Hobby
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string? Name { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    public int? HoursPerWeek { get; set; }

    [MaxLength(200)]
    public string? FavoriteAspect { get; set; }

    public int? StartedYear { get; set; }
}
