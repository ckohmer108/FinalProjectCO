using FinalProject.Data;
using FinalProject.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddOpenApiDocument(options =>
{
    options.Title = "Final Project API";
    options.Version = "v1";
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();

    if (!dbContext.StudentProfiles.Any())
    {
        dbContext.StudentProfiles.Add(new StudentProfile
        {
            FullName = "Charlie Ohmer",
            CollegeProgram = "Clermont IT",
            YearInProgram = "Sophmore",
            FavoriteMajorCourse = "Web Design",
            FavoriteElectiveCourse = "interpersonnal communication"
        });
    }

    if (!dbContext.Hobbies.Any())
    {
        dbContext.Hobbies.Add(new Hobby
        {
            Name = "Magic The Gathering",
            Description = "I love the game aspect more than collecting",
            HoursPerWeek = 8,
            FavoriteAspect = "getting together with friends to play",
            StartedYear = 2021
        });
    }

    dbContext.SaveChanges();
}

app.UseOpenApi();
app.UseSwaggerUi();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
