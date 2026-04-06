import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = "http://localhost:5171/api";

  getMenu() { 
    return this.http.get(this.baseUrl + "/menu"); 
  }
  getCart() { 
    return this.http.get(this.baseUrl + "/cart"); 
  }
  addToCart(item: any) { 
    return this.http.post(this.baseUrl + "/cart/add", item); 
  }
  removeFromCart(itemId: number) { 
    return this.http.delete(this.baseUrl + "/cart/remove/" + itemId); 
  }
  placeOrder(userId: number) { 
    return this.http.post(this.baseUrl + "/order/place?userId=" + userId, {}); 
  }
}
