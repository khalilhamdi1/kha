namespace Projet.Data
{
    public class Produit
    {
        public int Id { get; set; }
        public string image { get; set; } // Store the image file name or path
        public string cin { get; set; }
        
        public string nom { get; set; }
        public string description { get; set; }
        public int montant { get; set; }

        public decimal pourcentage { get; set; }
        public DateTime dateDeDebut { get; set; } // Start date
        public DateTime dateDeFin { get; set; }   // End date
                                                  // Seuls les 2 champs demandés
        public string CreatedByUserId { get; set; }
        

        public bool EstVendu { get; set; }

        // 🔹 NOUVEAU : Un produit peut avoir plusieurs investissements
        public ICollection<Investissement> Investissements { get; set; } = new List<Investissement>();
        // On utilise l'énumération et on définit la valeur par défaut
        public ProduitStatus Status { get; set; } = ProduitStatus.PendingInitial;
    }
}
