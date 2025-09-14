namespace Projet.Data
{
    public enum ProduitStatus
    {
        PendingInitial,  // En attente d'approbation initiale
        PendingFinal,    // En attente d'approbation finale (après approbation initiale)
        Approved,        // Approuvé (approbation finale)
        Rejected         // Rejeté
    }
}
