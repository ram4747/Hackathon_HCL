import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AdminService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'http://localhost:5171/api/admin';

  getMenuItems(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/menu`);
  }

  addMenuItem(item: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/menu`, item);
  }

  updateMenuItem(id: number, item: any): Observable<any> {
    return this.http.put(`${this.apiUrl}/menu/update/${id}`, item);
  }

  deleteMenuItem(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/menu/delete/${id}`);
  }

  getOrders(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/orders`);
  }

  getPromotions(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/promotions`);
  }

  addPromotion(promo: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/promotion`, promo);
  }

  updatePromotion(id: number, promo: any): Observable<any> {
    return this.http.put(`${this.apiUrl}/promotion/update/${id}`, promo);
  }

  deletePromotion(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/promotion/delete/${id}`);
  }
}
