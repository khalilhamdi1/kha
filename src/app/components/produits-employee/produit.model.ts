import { ProduitStatus } from "./produit-status.enum";

export interface MonProduit {
    id: number;
    image: string ;
    nom: string | null;
    description: string | null;
    montant: number;
    pourcentage: number;
    dateDeDebut: string; // ou Date si vous préférez
    dateDeFin: string;   // ou Date si vous préférez
    createdByUserId: string;
    status: ProduitStatus; // Ajoutez cette propriété
  }