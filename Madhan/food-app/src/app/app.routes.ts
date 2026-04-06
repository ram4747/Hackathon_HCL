import { Routes } from '@angular/router';
import { DashboardComponent } from './pages/dashboard/dashboard.component';
import { MenuComponent } from './pages/menu/menu.component';
import { CartComponent } from './pages/cart/cart.component';

export const routes: Routes = [
  { path: '', component: DashboardComponent },
  { path: 'menu', component: MenuComponent },
  { path: 'cart', component: CartComponent }
];