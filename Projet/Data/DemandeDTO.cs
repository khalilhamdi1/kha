namespace Projet.Data
{
    public class DemandeDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string email { get; set; }
        public IFormFile? image { get; set; }
        public long montantDemander { get; set; }
    }
}
