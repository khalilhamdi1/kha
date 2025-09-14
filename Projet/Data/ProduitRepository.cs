using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Projet.Data
{
    public class ProduitRepository
    {
        private readonly ApplicationDbContext _context;

        public ProduitRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddProduitAsync(Produit produit)
        {
            // Le statut est déjà défini sur "ProduitStatus.PendingInitial" par défaut dans le modèle.
            await _context.Set<Produit>().AddAsync(produit);
            await _context.SaveChangesAsync();
        }

        public async Task<Produit> GetProduitByIdAsync(int id)
        {
            return await _context.Produits.FindAsync(id);
        }

        /// <summary>
        /// Méthode générique pour récupérer une liste de produits en fonction de leur statut.
        /// Remplace les anciennes méthodes GetPendingProduitsAsync et GetApprovedProduitsAsync.
        /// </summary>
        /// <param name="status">Le statut des produits à rechercher (ex: ProduitStatus.PendingInitial).</param>
        public async Task<List<Produit>> GetProduitsByStatusAsync(ProduitStatus status)
        {
            return await _context.Produits
                                 .Where(p => p.Status == status)
                                 .ToListAsync();
        }

        /// <summary>
        /// Effectue l'approbation initiale d'un produit.
        /// Change le statut de PendingInitial à PendingFinal.
        /// </summary>
        public async Task ApproveInitialAsync(int id)
        {
            var produit = await _context.Produits.FindAsync(id);
            if (produit == null)
            {
                throw new Exception("Produit non trouvé."); // Le contrôleur le transformera en NotFound
            }

            if (produit.Status != ProduitStatus.PendingInitial)
            {
                throw new InvalidOperationException("Le produit ne peut pas recevoir d'approbation initiale car il n'est pas dans l'état 'En attente initiale'.");
            }

            produit.Status = ProduitStatus.PendingFinal;
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Effectue l'approbation finale d'un produit.
        /// Change le statut de PendingFinal à Approved.
        /// </summary>
        public async Task ApproveFinalAsync(int id)
        {
            var produit = await _context.Produits.FindAsync(id);
            if (produit == null)
            {
                throw new Exception("Produit non trouvé.");
            }

            if (produit.Status != ProduitStatus.PendingFinal)
            {
                throw new InvalidOperationException("Le produit ne peut pas recevoir d'approbation finale car il n'est pas dans l'état 'En attente finale'.");
            }

            produit.Status = ProduitStatus.Approved;
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Rejette un produit.
        /// Change le statut de PendingInitial ou PendingFinal à Rejected.
        /// </summary>
        public async Task RejectProduitAsync(int id)
        {
            var produit = await _context.Produits.FindAsync(id);
            if (produit == null)
            {
                throw new Exception("Produit non trouvé.");
            }

            // Un produit ne peut être rejeté que s'il est en attente.
            if (produit.Status != ProduitStatus.PendingInitial && produit.Status != ProduitStatus.PendingFinal)
            {
                throw new InvalidOperationException("Le produit ne peut pas être rejeté car il est déjà approuvé ou rejeté.");
            }

            produit.Status = ProduitStatus.Rejected;
            await _context.SaveChangesAsync();
        }

        public async Task UpdateProduitAsync(int id, Produit model)
        {
            var produit = await _context.Produits.FindAsync(id);
            if (produit == null)
            {
                throw new Exception("Produit not found");
            }

            produit.nom = model.nom;
            produit.description = model.description;
            produit.montant = model.montant;
            produit.pourcentage = model.pourcentage;
            produit.dateDeDebut = model.dateDeDebut;
            produit.dateDeFin = model.dateDeFin;

            // Ne met à jour les chemins des fichiers que s'ils sont fournis dans le modèle de mise à jour.
            // La logique de suppression/remplacement du fichier physique est dans le contrôleur.
            if (!string.IsNullOrEmpty(model.image))
            {
                produit.image = model.image;
            }
            if (!string.IsNullOrEmpty(model.cin))
            {
                produit.cin = model.cin;
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Supprime un produit de la base de données (nom corrigé).
        /// </summary>
        public async Task DeleteProduitAsync(int id)
        {
            var produit = await _context.Produits.FindAsync(id);
            if (produit == null)
            {
                throw new Exception("Produit non trouvé");
            }
            _context.Produits.Remove(produit);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Produit>> GetProduitsByEmployeeIdAsync(string employeeId)
        {
            return await _context.Produits
                                 .Where(p => p.CreatedByUserId == employeeId)
                                 .ToListAsync();
        }
    }
}