export type OrderStatus = 'Pending' | 'Shipped' | 'Cancelled';

export interface Order {
  orderId: string;
  customerName: string;
  status: OrderStatus;
  total: number;
  items: string[];
}

export interface ChatRequest {
  message: string;
  conversationId?: string;
}

export interface ChatResponse {
  text: string;
  type: 'text' | 'order' | 'confirmation';
  order?: Order;
  pendingAction?: string;
  conversationId: string;
}

export interface ChatMessage {
  id: string;
  role: 'user' | 'assistant';
  text: string;
  type: 'text' | 'order' | 'confirmation';
  order?: Order;
  pendingAction?: string;
  timestamp: Date;
}
