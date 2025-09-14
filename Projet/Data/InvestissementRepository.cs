using Microsoft.EntityFrameworkCore;
using Projet.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Projet.Repositories
{
    public class InvestissementRepository
    {
        private readonly ApplicationDbContext _context;

        public InvestissementRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Ajouter un investissement
        public async Task<Investissement> AjouterInvestissementAsync(Investissement investissement)
        {
            _context.Investissements.Add(investissement);
            await _context.SaveChangesAsync();

            // Recalculer le pourcentage du produit
            await RecalculerPourcentageProduit(investissement.ProduitId);

            return investissement;
        }
        public async Task<Employee> GetEmployeeByIdAsync(int employeeId)
        {
            return await _context.Employees.FindAsync(employeeId);
        }

        public async Task<Investissement> GetByEmployeeAndProduitAsync(int employeeId, int produitId)
        {
            return await _context.Investissements
                .FirstOrDefaultAsync(i => i.EmployeeId == employeeId && i.ProduitId == produitId);
        }

        public async Task UpdateEmployeeAsync(Employee employee)
        {
            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();
        }

        // Obtenir tous les investissements avec détails
        public async Task<List<Investissement>> GetAllAsync()
        {
            return await _context.Investissements
                .Include(i => i.Employee) // Charger l'employé
                .Include(i => i.Produit)  // Charger le produit
                .ToListAsync();
        }

        // Obtenir les investissements d'un employé précis
        public async Task<List<Investissement>> GetByEmployeeIdAsync(int employeeId)
        {
            return await _context.Investissements
                .Where(i => i.EmployeeId == employeeId)
                .Include(i => i.Produit)
                .ToListAsync();
        }


        // Recalculer le pourcentage du produit après chaque investissement
        private async Task RecalculerPourcentageProduit(int produitId)
        {
            var produit = await _context.Produits.FindAsync(produitId);
            if (produit == null) return;

            var totalInvesti = _context.Investissements
                .Where(i => i.ProduitId == produitId)
                .Sum(i => i.MontantInvesti);

            if (produit.montant > 0)
            {
                produit.pourcentage = (totalInvesti / produit.montant) * 100;
            }
            else
            {
                produit.pourcentage = 0; // ou une autre valeur par défaut
            }

            await _context.SaveChangesAsync();
        }

        public async Task<bool> AjouterInvestissementAsync(int employeeId, int produitId, decimal montantInvesti)
        {
            // Vérifier que l'employé existe
            var employee = await _context.Employees.FindAsync(employeeId);
            if (employee == null) return false;

            // Vérifier que le produit existe (et charger ses investissements)
            var produit = await _context.Produits
                .Include(p => p.Investissements)
                .FirstOrDefaultAsync(p => p.Id == produitId);
            if (produit == null) return false;



            // Vérifier que l'employé a assez de points
            if (employee.nb_point == null || employee.nb_point < montantInvesti)
                return false;

            // Créer l'investissement
            var investissement = new Investissement
            {
                EmployeeId = employeeId,
                ProduitId = produitId,
                MontantInvesti = montantInvesti,
                DateInvestissement = DateTime.Now
            };
            _context.Investissements.Add(investissement);

            // Déduire les points de l'employé
            employee.nb_point -= montantInvesti;

            // Mettre à jour le pourcentage du produit
            var totalInvesti = produit.Investissements.Sum(i => i.MontantInvesti) + montantInvesti;

            if (produit.montant > 0)
            {
                // Calculer le nouveau pourcentage
                var nouveauPourcentage = (decimal)totalInvesti / produit.montant * 100;

                // Vérifier si le pourcentage dépasse 100
                if (nouveauPourcentage > 100)
                {
                    Console.WriteLine("Impossible d'investir : le pourcentage ne peut pas dépasser 100%.");
                    return false; // Refus de l'investissement
                }
                else
                {
                    produit.pourcentage = nouveauPourcentage;
                }
            }

            else
                produit.pourcentage = 0;

            // Sauvegarder
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Investissement>> GetAllWithDetailsAsync()
        {
            return await _context.Investissements // Supposons que votre DbSet s'appelle "Investissements"
                                 .Include(inv => inv.Employee) // Charge l'employé associé
                                 .Include(inv => inv.Produit)  // Charge le produit associé
                                 .ToListAsync();
        }

        public async Task<IEnumerable<Investissement>> GetByEmployeeIdWithDetailsAsync(int employeeId)
        {
            // On filtre les investissements par l'ID de l'employé
            return await _context.Investissements
                                 .Include(inv => inv.Employee)
                                 .Include(inv => inv.Produit)
                                 .Where(inv => inv.EmployeeId == employeeId)
                                 .OrderByDescending(inv => inv.DateInvestissement) // Optionnel : trier par date
                                 .ToListAsync();
        }

        public async Task<decimal> GetTotalInvestiPourProduitAsync(int produitId)
        {
            return await _context.Investissements
                                 .Where(inv => inv.ProduitId == produitId)
                                 .SumAsync(inv => inv.MontantInvesti);
        }


        /// <summary>
        /// Récupère un produit avec tous ses investissements et les employés associés.
        /// C'est la méthode clé pour la distribution des gains, très performante.
        /// </summary>
        public async Task<Produit> GetProduitAvecInvestisseursAsync(int produitId)
        {
            return await _context.Produits
                .Include(p => p.Investissements)
                    .ThenInclude(i => i.Employee) // Charge les employés liés aux investissements
                .FirstOrDefaultAsync(p => p.Id == produitId);
        }

     

        /// <summary>
        /// Calcule la somme totale investie sur un produit spécifique.
        /// Nécessaire pour le calcul des pourcentages.
        /// </summary>
      



        

        /// <summary>
        /// Prépare l'ajout d'un nouvel investissement en mémoire.
        /// </summary>
        public async Task AddInvestissementAsync(Investissement investissement)
        {
            await _context.Investissements.AddAsync(investissement);
        }

        /// <summary>
        /// Prépare la mise à jour d'un employé en mémoire.
        /// </summary>
        public void UpdateEmployee(Employee employee)
        {
            // Pas besoin d'async ici, car cela modifie juste l'état de l'entité en mémoire.
            _context.Employees.Update(employee);
        }

        public async Task<Produit> GetProduitByIdAsync(int produitId)
        {
            return await _context.Produits.FindAsync(produitId);
        }

        /// <summary>
        /// Récupère un investissement par son identifiant unique.
        /// </summary>
        /// <param name="id">L'ID de l'investissement.</param>
        /// <returns>L'entité Investissement ou null si elle n'est pas trouvée.</returns>
        public async Task<Investissement> GetByIdAsync(int id)
        {
            return await _context.Investissements.FindAsync(id);
        }

        /// <summary>
        /// Supprime une entité Investissement de la base de données.
        /// </summary>
        /// <param name="investissement">L'entité à supprimer.</param>
        public async Task DeleteAsync(Investissement investissement)
        {
            if (investissement != null)
            {
                _context.Investissements.Remove(investissement);
                // La sauvegarde des changements est gérée ici pour s'assurer que
                // la suppression est bien appliquée à la base de données.
                await _context.SaveChangesAsync();
            }
        }





        #region --- Sauvegarde ---

        /// <summary>
        /// Sauvegarde toutes les modifications (Add, Update, Delete) en une seule transaction.
        /// C'est la méthode qui exécute réellement les changements dans la base de données.
        /// </summary>
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
        #endregion // <--- AJOUTEZ CETTE LIGNE
    }
}
