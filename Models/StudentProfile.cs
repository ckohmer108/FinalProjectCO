using System.ComponentModel.DataAnnotations;

namespace FinalProject.Models;

public class StudentProfile
{
    public int Id { get; set; }

    [MaxLength(200)]
    public string? FullName { get; set; }

    [MaxLength(200)]
    public string? CollegeProgram { get; set; }

    [MaxLength(50)]
    public string? YearInProgram { get; set; }

    [MaxLength(200)]
    public string? FavoriteMajorCourse { get; set; }

    [MaxLength(200)]
    public string? FavoriteElectiveCourse { get; set; }
}
