import { describe, it, expect } from 'vitest';
import { render, screen } from '@testing-library/react';
import { OrderCard } from '../components/OrderCard';
import { Order } from '../types';

describe('OrderCard', () => {
  const pendingOrder: Order = {
    orderId: 'ORD-101',
    customerName: 'Alice Johnson',
    status: 'Pending',
    total: 124.99,
    items: ['Wireless Mouse', 'USB-C Hub', 'Laptop Stand'],
  };

  const shippedOrder: Order = {
    orderId: 'ORD-102',
    customerName: 'Bob Smith',
    status: 'Shipped',
    total: 249.5,
    items: ['Mechanical Keyboard', 'Monitor Arm'],
  };

  const cancelledOrder: Order = {
    orderId: 'ORD-103',
    customerName: 'Carol Davis',
    status: 'Cancelled',
    total: 89.0,
    items: ['Webcam HD Pro'],
  };

  it('renders order ID and customer name', () => {
    render(<OrderCard order={pendingOrder} />);
    expect(screen.getByText('ORD-101')).toBeInTheDocument();
    expect(screen.getByText('Alice Johnson')).toBeInTheDocument();
  });

  it('renders total formatted to 2 decimal places', () => {
    render(<OrderCard order={pendingOrder} />);
    expect(screen.getByText('124.99')).toBeInTheDocument();
  });

  it('renders all items', () => {
    render(<OrderCard order={pendingOrder} />);
    expect(screen.getByText('Wireless Mouse')).toBeInTheDocument();
    expect(screen.getByText('USB-C Hub')).toBeInTheDocument();
    expect(screen.getByText('Laptop Stand')).toBeInTheDocument();
  });

  it('shows item count', () => {
    render(<OrderCard order={pendingOrder} />);
    expect(screen.getByText('Items (3)')).toBeInTheDocument();
  });

  it('renders Pending status badge', () => {
    render(<OrderCard order={pendingOrder} />);
    expect(screen.getByText('Pending')).toBeInTheDocument();
  });

  it('renders Shipped status badge', () => {
    render(<OrderCard order={shippedOrder} />);
    expect(screen.getByText('Shipped')).toBeInTheDocument();
  });

  it('renders Cancelled status badge', () => {
    render(<OrderCard order={cancelledOrder} />);
    expect(screen.getByText('Cancelled')).toBeInTheDocument();
  });

  it('displays total with two decimal places for whole numbers', () => {
    render(<OrderCard order={cancelledOrder} />);
    expect(screen.getByText('89.00')).toBeInTheDocument();
  });
});
