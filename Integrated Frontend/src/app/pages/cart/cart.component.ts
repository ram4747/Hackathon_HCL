declare const alert: (message?: any) => void;
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { ApiService } from '../../services/api.service';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './cart.component.html'
})
export class CartComponent implements OnInit {
  cart: any[] = [];
  menu: any[] = [];
  totalPrice: number = 0;
  orderPlaced: boolean = false;

  constructor(private api: ApiService, private router: Router) {}

  ngOnInit() {
    this.orderPlaced = false;
    this.api.getMenu().subscribe((menuRes: any) => {
      this.menu = menuRes;
      this.api.getCart().subscribe((cartRes: any) => {
        this.cart = cartRes.map((cartItem: any) => {
          const menuItem = this.menu.find(m => m.itemId === cartItem.itemId);
          return {
            ...cartItem,
            name: menuItem ? menuItem.name : 'Unknown',
            price: menuItem ? menuItem.price : 0,
            category: menuItem ? menuItem.category : '',
            subtotal: menuItem ? menuItem.price * cartItem.quantity : 0
          };
        });
        this.totalPrice = this.cart.reduce((sum, item) => sum + item.subtotal, 0);
      });
    });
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

  removeItem(itemId: number) {
    this.api.removeFromCart(itemId).subscribe(() => {
      this.ngOnInit();
    });
  }

  placeOrder() {
    this.api.placeOrder(1).subscribe(() => {
      this.cart = [];
      this.totalPrice = 0;
      this.orderPlaced = true;
    });
  }

  cancelOrder() {
    // Clear all items from cart one by one
    const removeAll = this.cart.map(item =>
      this.api.removeFromCart(item.itemId).toPromise()
    );
    Promise.all(removeAll).then(() => {
      this.cart = [];
      this.totalPrice = 0;
      this.goMenu();
    });
  }

  goMenu() {
    this.router.navigate(['/menu']);
  }
}