import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { OrderService } from '../../services/order.service';
import { Order } from '../../models/order.model';
import { ChangeDetectorRef } from '@angular/core';

@Component({
  selector: 'app-order-details',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './order-details.html',
  styleUrl: './order-details.css'
})
export class OrderDetailsComponent implements OnInit, OnDestroy {

  order: Order | null = null;
  loading = true;
  error = '';
  lastUpdated: Date | null = null;
  private pollInterval: any;

  constructor(
    private route: ActivatedRoute,
    private orderService: OrderService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    console.log('Order ID from route:', id);
    this.fetchOrder(id);

    this.pollInterval = setInterval(() => {
      if (this.order?.status !== 'Delivered') {
        this.fetchOrder(id);
      }
    }, 10000);
  }

  fetchOrder(id: number): void {
    this.orderService.getOrderById(id).subscribe({
      next: (data: Order) => {
        console.log('Order data received:', data);
        this.order = data;
        this.loading = false;
        this.lastUpdated = new Date();
        this.cdr.detectChanges();
      },
      error: (err: any) => {
        console.error('Error:', err);
        this.error = `Failed to load order details. Status: ${err.status}`;
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  isPolling(): boolean {
    return this.order?.status !== 'Delivered';
  }

  getStep(): number {
    switch (this.order?.status) {
      case 'Pending':   return 1;
      case 'Preparing': return 2;
      case 'Delivered': return 3;
      default:          return 0;
    }
  }

  getStatusClass(): string {
    switch (this.order?.status) {
      case 'Pending':   return 'bg-warning text-dark';
      case 'Preparing': return 'bg-primary text-white';
      case 'Delivered': return 'bg-success text-white';
      default:          return 'bg-secondary text-white';
    }
  }

  ngOnDestroy(): void {
    clearInterval(this.pollInterval);
  }
}