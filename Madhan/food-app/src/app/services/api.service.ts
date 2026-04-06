import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class ApiService {
  baseUrl = "http://localhost:5214/api";  // ← changed to 5214

  constructor(private http: HttpClient) {}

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