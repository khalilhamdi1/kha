using Microsoft.EntityFrameworkCore;

namespace Projet.Data
{
    public class expertJuridiqueRepository
    {

        private readonly expertJuridiqueDbContext _expertJuridiqueDbContext;

        public expertJuridiqueRepository(expertJuridiqueDbContext expertJuridiqueDbContext)
        {
            _expertJuridiqueDbContext = expertJuridiqueDbContext;
        }

        public async Task AddexpertJuridiqueAsync(expertJuridique expertJuridiquee)
        {
            await _expertJuridiqueDbContext.Set<expertJuridique>().AddAsync(expertJuridiquee);
            await _expertJuridiqueDbContext.SaveChangesAsync();
        }

        public async Task<List<expertJuridique>> GetAllexpertJuridiqueAsync()
        {
            return await _expertJuridiqueDbContext.expertJuridiques.ToListAsync();
        }

        public async Task<expertJuridique> GetexpertJuridiquesByIdAsync(int id)
        {
            return await _expertJuridiqueDbContext.expertJuridiques.FindAsync(id);
        }

        public async Task UpdateexpertJuridiqueAsync(int id, expertJuridique model)
        {
            var expertJuridiquee = await _expertJuridiqueDbContext.expertJuridiques.FindAsync(id);
            if (expertJuridiquee == null)
            {
                throw new Exception("expertJuridiques not found");
            }
            expertJuridiquee.nom = model.nom;
            expertJuridiquee.specialite = model.specialite;
            expertJuridiquee.Nombre_experience = model.Nombre_experience;
            expertJuridiquee.telephone = model.telephone;
            expertJuridiquee.Email = model.Email;
            
            expertJuridiquee.desciption = model.desciption;
            
            await _expertJuridiqueDbContext.SaveChangesAsync();
        }

        public async Task DeleteexpertJuridiqueeAsnyc(int id)
        {
            var expertJuridiquee = await _expertJuridiqueDbContext.expertJuridiques.FindAsync(id);
            if (expertJuridiquee == null)
            {
                throw new Exception("expertJuridiquee not found");
            }
            _expertJuridiqueDbContext.expertJuridiques.Remove(expertJuridiquee);
            await _expertJuridiqueDbContext.SaveChangesAsync();
        }

        public async Task<expertJuridique> GetexpertJuridiqueeByEmail(string email)
        {
            return await _expertJuridiqueDbContext.expertJuridiques.Where(x => x.Email == email).FirstOrDefaultAsync();
        }
    }
}
