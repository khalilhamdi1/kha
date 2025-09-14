using Microsoft.EntityFrameworkCore;

namespace Projet.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

       



        // === Déclaration des tables ===
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Produit> Produits { get; set; }
        public DbSet<Investissement> Investissements { get; set; }

        // === Configuration des relations et contraintes ===
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // === Configuration de l'entité Employee ===
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.Id);

                // Email unique
                entity.HasIndex(e => e.Email).IsUnique();

                // Décimal avec précision définie
                entity.Property(e => e.nb_point)
                      .HasPrecision(18, 2);

                // Relation : un employé a plusieurs investissements
                entity.HasMany(e => e.Investissements)
                      .WithOne(i => i.Employee)
                      .HasForeignKey(i => i.EmployeeId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // === Configuration de l'entité Produit ===
            modelBuilder.Entity<Produit>(entity =>
            {
                entity.HasKey(p => p.Id);

                // Pourcentage avec précision définie
                entity.Property(p => p.pourcentage)
                      .HasColumnType("decimal(5,2)");

                // Relation : un produit a plusieurs investissements
                entity.HasMany(p => p.Investissements)
                      .WithOne(i => i.Produit)
                      .HasForeignKey(i => i.ProduitId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // === Configuration de l'entité Investissement ===
            modelBuilder.Entity<Investissement>(entity =>
            {
                entity.HasKey(i => i.Id);
                // Précision pour le nouveau champ GainNetRealise
                entity.Property(e => e.GainNetRealise).HasPrecision(18, 2);

                // MontantInvesti avec précision définie
                entity.Property(i => i.MontantInvesti)
                      .HasPrecision(18, 2);

                // Les relations avec Employee et Produit
                // sont déjà configurées dans leurs entités respectives
            });

        }

        
    }
}

        

    

