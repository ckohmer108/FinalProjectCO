using FinalProject.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();

    public DbSet<Hobby> Hobbies => Set<Hobby>();
}
