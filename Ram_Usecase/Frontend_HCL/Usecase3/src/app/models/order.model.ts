export interface OrderItem {
  orderItemId: number;
  itemId: number;
  quantity: number;
}

export interface Order {
  orderId: number;
  userId: number;
  totalAmount: number;
  status: string;
  createdAt: string;
  items: OrderItem[];
}