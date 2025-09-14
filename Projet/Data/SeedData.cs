using Microsoft.EntityFrameworkCore;

namespace Projet.Data
{
    public static class SeedData
    {
        public static void Initialize(IHost app)
        {
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var dbContext = services.GetRequiredService<ApplicationDbContext>();

                    // Run pending migrations
                    dbContext.Database.Migrate();

                    if (!dbContext.Employees.Any(e => e.IsAdmin))
                    {
                        Console.WriteLine("Creating default admin...");

                        dbContext.Employees.Add(new Employee
                        {
                            Name = "Admin",
                            Type_utilisateur = "Admin",
                            Email = "admin@example.com",
                            // CORRECTED: Always hash passwords
                            Password = BCrypt.Net.BCrypt.HashPassword("admin123"),
                            nb_point = 999999999,
                            IsAdmin = true
                        });

                        dbContext.SaveChanges();
                        Console.WriteLine("Default admin created successfully.");
                    }
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "An error occurred while seeding the database.");
                }
            }
        }
    }
}