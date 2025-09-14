namespace Projet.Dtos
{
    public class InvestissementCreateDto
    {
        public int EmployeeId { get; set; }
        public int ProduitId { get; set; }

        // Le pourcentage que représente cet investissement par rapport au total investi sur le produit.
        public decimal MontantInvesti { get; set; }
    }
}