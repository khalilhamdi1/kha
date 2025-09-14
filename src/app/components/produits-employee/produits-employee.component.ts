import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ProduitService } from './produit.service';
import { MonProduit } from './produit.model';
import { HeaderComponent } from "../header/header.component";
import { ProduitStatus } from './produit-status.enum'; // <-- Importer le nouvel enum
import { MatIconModule } from '@angular/material/icon';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-produits-employee',
  standalone: true,
  imports: [CommonModule, RouterModule, HeaderComponent,MatIconModule, FormsModule],
  templateUrl: './produits-employee.component.html',
  styleUrls: ['./produits-employee.component.css']
})
export class ProduitsEmployeeComponent implements OnInit {
  produits: MonProduit[] = [];
  isLoading: boolean = false;
  errorMessage: string = '';
  employeeId: string = '';
  hasProduits: boolean = false;

  // Rendre l'enum accessible depuis le template
  ProduitStatus = ProduitStatus;

  // Les constantes ne sont plus nécessaires, nous utiliserons l'enum directement

  constructor(
    private produitService: ProduitService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit() {
    this.route.paramMap.subscribe(params => {
      const employeeIdFromRoute = params.get('employeeId');
      
      if (employeeIdFromRoute) {
        this.employeeId = employeeIdFromRoute;
        this.loadProduitsByEmployee();
      } else {
        // Logique de fallback si nécessaire
        this.errorMessage = "ID de l'employé manquant dans l'URL.";
      }
    });
  }

  loadEmployeeId() {
    const user = localStorage.getItem('currentUser');
    if (user) {
      const userData = JSON.parse(user);
      this.employeeId = userData.id || userData.userId || userData.employeeId;
    }
    
    if (!this.employeeId) {
      this.employeeId = '123'; // Fallback pour les tests
    }
  }

  // Le reste du code reste inchangé...
 loadProduitsByEmployee() {
    if (!this.employeeId) {
      this.errorMessage = 'ID employé non trouvé';
      return;
    }
    this.isLoading = true;
    this.errorMessage = '';

    this.produitService.getProduitsByEmployeeId(this.employeeId).subscribe({
      next: (produitsRecus) => { // 'produitsRecus' est de type Produit[] avec status: string

        // --- DÉBUT DE LA TRANSFORMATION ---
        this.produits = produitsRecus.map(p => {
          return {
            ...p, // Copie toutes les propriétés existantes (id, nom, etc.)
            status: p.status as ProduitStatus // Dit à TypeScript de traiter la chaîne comme un membre de l'enum
          };
        });
        // --- FIN DE LA TRANSFORMATION ---

        this.hasProduits = this.produits.length > 0;
        this.isLoading = false;
      },
      error: (error) => {
        this.errorMessage = 'Erreur lors du chargement des produits';
        this.isLoading = false;
        console.error('Erreur:', error);
      }
    });
  }


 

  // --- MÉTHODES D'AFFICHAGE MISES À JOUR ---

  getStatusBadgeClass(status: ProduitStatus): string {
    switch (status) {
      case ProduitStatus.Approved: return 'badge-approved';
      case ProduitStatus.PendingInitial: return 'badge-pending';
      case ProduitStatus.PendingFinal: return 'badge-pending-final'; // Nouvelle classe CSS potentielle
      case ProduitStatus.Rejected: return 'badge-rejected';
      default: return 'badge-default';
    }
  }

  getStatusText(status: ProduitStatus): string {
    switch (status) {
      case ProduitStatus.Approved: return 'Approuvé';
      case ProduitStatus.PendingInitial: return 'En attente initiale';
      case ProduitStatus.PendingFinal: return 'En attente finale';
      case ProduitStatus.Rejected: return 'Rejeté';
      default: return status || 'Inconnu';
    }
  }

  // --- MÉTHODES POUR LES STATISTIQUES MISES À JOUR ---

  getApprovedCount(): number {
    return this.produits.filter(p => p.status === ProduitStatus.Approved).length;
  }

  getPendingCount(): number {
    // On compte maintenant les deux statuts "pending"
    return this.produits.filter(p => 
      p.status === ProduitStatus.PendingInitial || p.status === ProduitStatus.PendingFinal
    ).length;
  }

  getRejectedCount(): number {
    return this.produits.filter(p => p.status === ProduitStatus.Rejected).length;
  }

  refreshProduits() {
    this.loadProduitsByEmployee();
  }

   ajouteProduit() {
    this.router.navigate(['/ajouteProduit']);
  }
}