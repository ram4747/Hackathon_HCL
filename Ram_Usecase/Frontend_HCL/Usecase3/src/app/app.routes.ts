import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'my-orders',
    pathMatch: 'full'
  },
  {
    path: 'my-orders',
    loadComponent: () =>
      import('./pages/my-orders/my-orders').then(m => m.MyOrdersComponent)
  },
  {
    path: 'order/:id',
    loadComponent: () =>
      import('./pages/order-details/order-details').then(m => m.OrderDetailsComponent)
  },
  {
    path: '**',
    redirectTo: 'my-orders'
  }
];