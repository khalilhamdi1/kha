using Microsoft.EntityFrameworkCore;

namespace Projet.Data
{
    public class expertJuridiqueDbContext : DbContext
    {
        public expertJuridiqueDbContext(DbContextOptions<expertJuridiqueDbContext> options) : base(options) { }

        public DbSet<expertJuridique> expertJuridiques { get; set; }
    }
}
