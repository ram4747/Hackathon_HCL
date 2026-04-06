import { Component } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  templateUrl: './dashboard.component.html'
})
export class DashboardComponent {
  constructor(private router: Router) {}

  goMenu() { this.router.navigate(['/menu']); }
  goCart() { this.router.navigate(['/cart']); }
}