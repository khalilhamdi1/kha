using Microsoft.EntityFrameworkCore;

namespace Projet.Data
{
    public class DemandeRepository
    {
        private readonly DemandeDbContext _DemandeDbContext;

        public DemandeRepository(DemandeDbContext DemandeDbContext)
        {
            _DemandeDbContext = DemandeDbContext;
        }

        public async Task AddDemandeAsync(Demande demande)
        {
            // Le status est déjà défini à "pending" par défaut dans le modèle
            await _DemandeDbContext.Set<Demande>().AddAsync(demande);
            await _DemandeDbContext.SaveChangesAsync();
        }



        public async Task<Demande> GetdemandeByIdAsync(int id)
        {
            return await _DemandeDbContext.Demandes.FindAsync(id);
        }

        public async Task<List<Demande>> GetAllDemandeAsync()
        {
            return await _DemandeDbContext.Demandes.ToListAsync();
        }


        public async Task UpdateDemandesAsync(int id, Demande model)
        {
            var demande = await _DemandeDbContext.Demandes.FindAsync(id);
            if (demande == null)
            {
                throw new Exception("demande not found");
            }
            
            demande.Name = model.Name;
            demande.email = model.email;
            demande.montantDemander = model.montantDemander;
            demande.image = model.image;


            await _DemandeDbContext.SaveChangesAsync();
        }

        public async Task DeletedemandeAsnyc(int id)
        {
            var produit = await _DemandeDbContext.Demandes.FindAsync(id);
            if (produit == null)
            {
                throw new Exception("utilisateur not found");
            }
            _DemandeDbContext.Demandes.Remove(produit);
            await _DemandeDbContext.SaveChangesAsync();
        }
    }
}
