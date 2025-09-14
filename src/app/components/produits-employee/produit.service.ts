import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { MonProduit as Produit } from './produit.model'; // <-- Chemin vers le modèle centralisé
import { buildApiUrl } from '../../services/api-config';

@Injectable({
  providedIn: 'root'
})
export class ProduitService {
  private apiUrl = 'https://localhost:7004/api/produit';

  constructor(private http: HttpClient) { }

  // --- MÉTHODES POUR RÉCUPÉRER LES LISTES ---

 getProduitsByEmployeeId(employeeId: string): Observable<Produit[]> { // Le type de retour est maintenant correct
  return this.http.get<Produit[]>(buildApiUrl(`/api/produit/employee/${employeeId}`));
}

  getPendingInitialProduits(): Observable<Produit[]> {
    return this.http.get<Produit[]>(buildApiUrl('/api/produit/pending-initial'));
  }

  getPendingFinalProduits(): Observable<Produit[]> {
    return this.http.get<Produit[]>(buildApiUrl('/api/produit/pending-final'));
  }
  
  getApprovedProducts(): Observable<Produit[]> {
    return this.http.get<Produit[]>(buildApiUrl('/api/produit/approved'));
  }

  getRejectedProduits(): Observable<Produit[]> {
    return this.http.get<Produit[]>(buildApiUrl('/api/produit/rejected'));
  }

  getProduitByID(id: number): Observable<Produit> {
    return this.http.get<Produit>(buildApiUrl(`/api/produit/${id}`));
  }

  // --- MÉTHODES POUR LES ACTIONS (CRÉATION, MISE À JOUR, SUPPRESSION) ---

  createProduit(produit: FormData): Observable<any> {
    return this.http.post(buildApiUrl('/api/produit'), produit);
  }

  updateProduit(id: number, formData: FormData): Observable<Produit> {
    // Assurez-vous que l'URL est correcte
    return this.http.put<Produit>(buildApiUrl(`/api/produit/${id}`), formData);
  }

  deleteProduit(id: number): Observable<any> {
    return this.http.delete(buildApiUrl(`/api/produit/${id}`));
  }

  // --- NOUVELLES MÉTHODES POUR L'APPROBATION ---

  approveInitial(id: number): Observable<any> {
    return this.http.patch(buildApiUrl(`/api/produit/${id}/approve-initial`), {});
  }

  approveFinal(id: number): Observable<any> {
    return this.http.patch(buildApiUrl(`/api/produit/${id}/approve-final`), {});
  }

  rejectProduit(id: number): Observable<any> {
    return this.http.patch(buildApiUrl(`/api/produit/${id}/reject`), {});
  }
}