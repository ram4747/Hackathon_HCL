import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { AuthService } from '../../services/auth.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.html'
})
export class Dashboard implements OnInit {
  public readonly authService = inject(AuthService);
  
  secureMessage = signal<string | null>(null);
  adminData = signal<string | null>(null);
  userError = signal<string | null>(null);
  adminError = signal<string | null>(null);

  isAdmin = computed(() => this.authService.userRole() === 'Admin');

  ngOnInit() {
    if (this.isAdmin()) {
      this.fetchAdminData();
    } else {
      this.fetchSecureData();
    }
  }

  fetchSecureData() {
    this.userError.set(null);
    this.authService.getSecureData().subscribe({
      next: (msg: any) => this.secureMessage.set(msg),
      error: (err: any) => this.userError.set('Failed to load secure data. ❌')
    });
  }

  fetchAdminData() {
    this.adminError.set(null);
    this.authService.getAdminData().subscribe({
      next: (msg: any) => this.adminData.set(msg),
      error: (err: any) => this.adminError.set('Admin access denied ❌')
    });
  }
}
