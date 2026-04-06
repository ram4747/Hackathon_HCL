declare const alert: (message?: any) => void;
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { ApiService } from '../../services/api.service';

@Component({
  selector: 'app-menu',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './menu.component.html',
  styles: [`
    .modal-overlay {
      position: fixed;
      top: 0; left: 0;
      width: 100%; height: 100%;
      background: rgba(0,0,0,0.5);
      display: flex;
      align-items: center;
      justify-content: center;
      z-index: 999;
    }
    .modal-box {
      background: white;
      border-radius: 16px;
      padding: 2rem;
      width: 90%;
      max-width: 420px;
      box-shadow: 0 10px 40px rgba(0,0,0,0.2);
    }
    .item-card:hover {
      transform: translateY(-4px);
      transition: 0.2s;
      box-shadow: 0 8px 20px rgba(0,0,0,0.15) !important;
    }
  `]
})
export class MenuComponent implements OnInit {
  menu: any[] = [];
  filteredMenu: any[] = [];
  selectedCategory: string = '';
  selectedItem: any = null;
  quantity: number = 1;
  cartCount: number = 0;

  constructor(private api: ApiService, private router: Router) {}

  ngOnInit() {
    this.api.getMenu().subscribe((res: any) => {
      this.menu = res;
      this.filteredMenu = res;
    });
    this.loadCartCount();
  }

  loadCartCount() {
    this.api.getCart().subscribe((res: any) => {
      this.cartCount = res.length;
    });
  }

  filterCategory(category: string) {
    this.selectedCategory = category;
    this.filteredMenu = category === ''
      ? this.menu
      : this.menu.filter(i => i.category === category);
  }

  getEmoji(category: string): string {
    const map: any = {
      'Pizza': '🍕',
      'Drinks': '🥤',
      'Dessert': '🍰',
      'Burger': '🍔',
      'Pasta': '🍝',
      'Salad': '🥗'
    };
    return map[category] || '🍽️';
  }

  openItem(item: any) {
    this.selectedItem = item;
    this.quantity = 1;
  }

  closeItem() {
    this.selectedItem = null;
    this.quantity = 1;
  }

  increaseQty() { this.quantity++; }
  decreaseQty() { if (this.quantity > 1) this.quantity--; }

  addToCart() {
    this.api.addToCart({
      itemId: this.selectedItem.itemId,
      quantity: this.quantity
    }).subscribe(() => {
      this.closeItem();
      this.loadCartCount();
      alert("✅ " + this.selectedItem?.name + " added to Cart!");
    });
  }

  goCart() {
    this.router.navigate(['/cart']);
  }
}