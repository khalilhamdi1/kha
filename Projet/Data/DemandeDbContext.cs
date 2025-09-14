using Microsoft.EntityFrameworkCore;

namespace Projet.Data
{
    public class DemandeDbContext :DbContext
    {
        public DemandeDbContext(DbContextOptions<DemandeDbContext> options) : base(options) { }

        public DbSet<Demande> Demandes { get; set; }
    }
}
