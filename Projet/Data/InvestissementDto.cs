namespace Projet.Dtos
{
    public class InvestissementDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string NameEmployee { get; set; }


        public int ProduitId { get; set; }
        public string NameProduit { get; set; }
        public decimal MontantInvesti { get; set; }

        public int montant { get; set; }
        /// Le pourcentage que représente cet investissement par rapport au total investi sur le produit.
        /// </summary>
        public double PourcentageDuProduit { get; set; }

        public decimal pourcentage { get; set; }

        // NOUVEAU CHAMP À AJOUTER
        public decimal? GainAjouteNet { get; set; }
        public decimal? CommissionAdmin { get; set; }
        public decimal? CommissionPromoteur { get; set; }
        public DateTime DateInvestissement { get; set; }
    }
}