namespace Projet.Data
{
    public class Investissement
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public int ProduitId { get; set; }
        public decimal MontantInvesti { get; set; }
        public DateTime DateInvestissement { get; set; }

        // --- NOUVEAUX CHAMPS À AJOUTER ---

        /// <summary>
        /// Le gain net qui a été réalisé sur cet investissement après la vente du produit.
        /// Nullable, car un investissement en cours n'a pas encore de gain réalisé.
        /// </summary>
        public decimal? GainNetRealise { get; set; }

        /// <summary>
        /// La date à laquelle l'investissement a été clôturé (et le gain payé).
        /// </summary>
        

        // --- Relations ---
        public virtual Employee Employee { get; set; }
        public virtual Produit Produit { get; set; }
    }
}
