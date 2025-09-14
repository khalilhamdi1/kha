import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatIconModule } from '@angular/material/icon';
import Swal from 'sweetalert2';

import { ProduitService } from './produit.service';
import { Produit } from './produit.model';
import { SafePipe } from './safe.pipe';
import { HeaderComponent } from "../../components/header/header.component"; // Assurez-vous que ce pipe existe et est importé

@Component({
  selector: 'app-validation',
  standalone: true,
  imports: [
    CommonModule,
    MatIconModule,
    SafePipe,
    HeaderComponent
],
  templateUrl: './validation.component.html',
  styleUrls: ['./validation.component.css']
})
export class ValidationComponent implements OnInit {
  // Deux listes pour les deux étapes de validation
  produitsInitiaux: Produit[] = [];
  produitsFinaux: Produit[] = [];
  
  // Gérer la vue actuellement affichée ('initial' ou 'final')
  currentView: 'initial' | 'final' = 'initial';
  isLoading = true;

  // Propriétés pour le modal d'image
  showImageModal = false;
  modalImageSrc = '';
  modalImageAlt = '';
  
  // Propriétés pour le modal PDF
  showPdfModal = false;
  modalPdfSrc = '';
  modalPdfTitle = '';
  pdfLoading = false;
  pdfError = false;

  constructor(private productService: ProduitService, private router: Router) {}

  ngOnInit(): void {
    this.loadAllProducts();
  }

  loadAllProducts(): void {
    this.isLoading = true;
    Promise.all([
      this.loadPendingInitialProducts(),
      this.loadPendingFinalProducts()
    ]).finally(() => this.isLoading = false);
  }

  loadPendingInitialProducts(): Promise<void> {
    return new Promise((resolve) => {
      this.productService.getPendingInitialProduits().subscribe({
        next: (products) => {
          this.produitsInitiaux = products;
          resolve();
        },
        error: (err) => {
          console.error('Erreur lors du chargement des produits initiaux', err);
          resolve(); // Résoudre même en cas d'erreur pour ne pas bloquer
        }
      });
    });
  }

  loadPendingFinalProducts(): Promise<void> {
    return new Promise((resolve) => {
      this.productService.getPendingFinalProduits().subscribe({
        next: (products) => {
          this.produitsFinaux = products;
          resolve();
        },
        error: (err) => {
          console.error('Erreur lors du chargement des produits finaux', err);
          resolve();
        }
      });
    });
  }

  setView(view: 'initial' | 'final'): void {
    this.currentView = view;
  }

  approveInitial(id: number): void {
    this.productService.approveInitial(id).subscribe({
      next: () => {
        Swal.fire('Succès', 'Produit validé pour l\'étape finale !', 'success');
        this.loadAllProducts();
      },
      error: (err) => Swal.fire('Erreur', `L'approbation initiale a échoué.`, 'error')
    });
  }

  approveFinal(id: number): void {
    this.productService.approveFinal(id).subscribe({
      next: () => {
        Swal.fire('Succès', 'Produit approuvé et publié !', 'success');
        this.loadAllProducts();
      },
      error: (err) => Swal.fire('Erreur', `L'approbation finale a échoué.`, 'error')
    });
  }

  rejectProduct(id: number): void {
    Swal.fire({
      title: 'Êtes-vous sûr ?',
      text: "Cette action rejettera le produit.",
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#d33',
      cancelButtonColor: '#3085d6',
      confirmButtonText: 'Oui, rejeter !',
      cancelButtonText: 'Annuler'
    }).then((result) => {
      if (result.isConfirmed) {
        this.productService.rejectProduct(id).subscribe({
          next: () => {
            Swal.fire('Rejeté', 'Le produit a été rejeté.', 'info');
            this.loadAllProducts();
          },
          error: (err) => Swal.fire('Erreur', 'Le rejet a échoué.', 'error')
        });
      }
    });
  }

  // --- Méthodes pour les modaux et la navigation ---

  openImageModal(imageSrc: string, imageAlt: string): void {
    this.modalImageSrc = imageSrc;
    this.modalImageAlt = imageAlt;
    this.showImageModal = true;
  }
  closeImageModal(): void { this.showImageModal = false; }

  openPdfModal(pdfSrc: string, pdfTitle: string): void {
    if (!pdfSrc || pdfSrc.endsWith('/')) {
        Swal.fire('Erreur', 'Aucun fichier PDF n\'est associé à ce produit.', 'error');
        return;
    }
    this.modalPdfSrc = pdfSrc;
    this.modalPdfTitle = pdfTitle;
    this.showPdfModal = true;
    this.pdfLoading = true;
    this.pdfError = false;
  }
  closePdfModal(): void { this.showPdfModal = false; }
  onPdfLoad(): void { this.pdfLoading = false; }
  onPdfError(): void { this.pdfLoading = false; this.pdfError = true; }
  retryPdfLoad(): void {
    this.pdfLoading = true; this.pdfError = false;
    const iframe = document.querySelector('.pdf-iframe') as HTMLIFrameElement;
    if (iframe) iframe.src = iframe.src;
  }
  downloadPdf(pdfSrc: string, pdfTitle: string): void {
    const link = document.createElement('a');
    link.href = pdfSrc;
    link.download = pdfTitle.replace(/ /g, '_') + '.pdf';
    link.target = '_blank';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
  }

  navigateToFAQ() { this.router.navigate(['/faq']); }
  Contact() { this.router.navigate(['/contact']); }
  menuadmin() { this.router.navigate(['/menuadmin']); }
  produitaimer() { this.router.navigate(['/produitaimer']); }
  logout() {
    Swal.fire({
      title: 'Êtes-vous sûr de vouloir vous déconnecter ?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Oui, déconnexion',
      cancelButtonText: 'Annuler'
    }).then((result) => {
      if (result.isConfirmed) {
        localStorage.clear();
        this.router.navigate(['/login']);
      }
    });
  }
}