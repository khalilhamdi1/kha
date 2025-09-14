import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Produit } from './produit.model'; // <-- Chemin vers le modèle centralisé
import { buildApiUrl } from '../../services/api-config'; // <-- Adaptez ce chemin si besoin

@Injectable({
  providedIn: 'root'
})
export class ProduitService {
  constructor(private http: HttpClient) { }

  // --- NOUVELLES MÉTHODES POUR LA VALIDATION ---

  /**
   * Récupère les produits en attente de validation initiale (PendingInitial).
   */
  getPendingInitialProduits(): Observable<Produit[]> {
    return this.http.get<Produit[]>(buildApiUrl('/api/produit/pending-initial'));
  }

  /**
   * Récupère les produits en attente de validation finale (PendingFinal).
   */
  getPendingFinalProduits(): Observable<Produit[]> {
    return this.http.get<Produit[]>(buildApiUrl('/api/produit/pending-final'));
  }

  /**
   * Approuve un produit pour la première étape.
   * Le statut passe de PendingInitial à PendingFinal.
   */
  approveInitial(id: number): Observable<any> {
    return this.http.patch(buildApiUrl(`/api/produit/${id}/approve-initial`), {});
  }

  /**
   * Approuve un produit pour l'étape finale.
   * Le statut passe de PendingFinal à Approved.
   */
  approveFinal(id: number): Observable<any> {
    return this.http.patch(buildApiUrl(`/api/produit/${id}/approve-final`), {});
  }

  /**
   * Rejette un produit qui est en attente (initiale ou finale).
   */
  rejectProduct(id: number): Observable<any> {
    return this.http.patch(buildApiUrl(`/api/produit/${id}/reject`), {});
  }

  // --- AUTRES MÉTHODES UTILES ---
  
  getProduitByID(id: number): Observable<Produit> {
    return this.http.get<Produit>(buildApiUrl(`/api/produit/${id}`));
  }

  deleteProduit(id: number): Observable<any> {
    return this.http.delete(buildApiUrl(`/api/produit/${id}`));
  }
}