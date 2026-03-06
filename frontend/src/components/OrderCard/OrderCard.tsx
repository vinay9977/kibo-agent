import React from 'react';
import { Order, OrderStatus } from '../../types';
import { Package, Truck, XCircle, DollarSign } from 'lucide-react';

interface OrderCardProps {
  order: Order;
}

const statusConfig: Record<OrderStatus, { color: string; bg: string; icon: React.ReactNode; label: string }> = {
  Pending: {
    color: '#b45309',
    bg: '#fef3c7',
    icon: <Package size={14} />,
    label: 'Pending',
  },
  Shipped: {
    color: '#15803d',
    bg: '#dcfce7',
    icon: <Truck size={14} />,
    label: 'Shipped',
  },
  Cancelled: {
    color: '#dc2626',
    bg: '#fee2e2',
    icon: <XCircle size={14} />,
    label: 'Cancelled',
  },
};

export const OrderCard: React.FC<OrderCardProps> = ({ order }) => {
  const status = statusConfig[order.status];

  return (
    <div style={styles.card}>
      {/* Header */}
      <div style={styles.header}>
        <div style={styles.orderId}>
          <Package size={16} color="#6366f1" />
          <span style={styles.orderIdText}>{order.orderId}</span>
        </div>
        <div style={{ ...styles.badge, backgroundColor: status.bg, color: status.color }}>
          {status.icon}
          <span style={styles.badgeText}>{status.label}</span>
        </div>
      </div>

      {/* Customer & Total */}
      <div style={styles.infoRow}>
        <div style={styles.infoItem}>
          <span style={styles.infoLabel}>Customer</span>
          <span style={styles.infoValue}>{order.customerName}</span>
        </div>
        <div style={styles.infoItem}>
          <span style={styles.infoLabel}>Total</span>
          <span style={styles.totalValue}>
            <DollarSign size={14} />
            {order.total.toFixed(2)}
          </span>
        </div>
      </div>

      {/* Items */}
      <div style={styles.itemsSection}>
        <span style={styles.infoLabel}>Items ({order.items.length})</span>
        <div style={styles.itemsList}>
          {order.items.map((item, i) => (
            <span key={i} style={styles.itemChip}>
              {item}
            </span>
          ))}
        </div>
      </div>
    </div>
  );
};

const styles: Record<string, React.CSSProperties> = {
  card: {
    background: '#ffffff',
    border: '1px solid #e2e8f0',
    borderRadius: '12px',
    padding: '16px',
    margin: '8px 0',
    boxShadow: '0 1px 3px rgba(0,0,0,0.08)',
    maxWidth: '420px',
    fontFamily: "'Inter', -apple-system, BlinkMacSystemFont, sans-serif",
  },
  header: {
    display: 'flex',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: '12px',
    paddingBottom: '12px',
    borderBottom: '1px solid #f1f5f9',
  },
  orderId: {
    display: 'flex',
    alignItems: 'center',
    gap: '8px',
  },
  orderIdText: {
    fontSize: '16px',
    fontWeight: 700,
    color: '#1e293b',
    letterSpacing: '-0.01em',
  },
  badge: {
    display: 'flex',
    alignItems: 'center',
    gap: '4px',
    padding: '4px 10px',
    borderRadius: '20px',
    fontSize: '12px',
    fontWeight: 600,
  },
  badgeText: {
    marginLeft: '2px',
  },
  infoRow: {
    display: 'flex',
    justifyContent: 'space-between',
    marginBottom: '12px',
  },
  infoItem: {
    display: 'flex',
    flexDirection: 'column',
    gap: '2px',
  },
  infoLabel: {
    fontSize: '11px',
    fontWeight: 600,
    color: '#94a3b8',
    textTransform: 'uppercase',
    letterSpacing: '0.05em',
  },
  infoValue: {
    fontSize: '14px',
    fontWeight: 500,
    color: '#334155',
  },
  totalValue: {
    fontSize: '14px',
    fontWeight: 700,
    color: '#1e293b',
    display: 'flex',
    alignItems: 'center',
  },
  itemsSection: {
    display: 'flex',
    flexDirection: 'column',
    gap: '6px',
  },
  itemsList: {
    display: 'flex',
    flexWrap: 'wrap',
    gap: '6px',
  },
  itemChip: {
    background: '#f1f5f9',
    color: '#475569',
    padding: '4px 10px',
    borderRadius: '6px',
    fontSize: '13px',
    fontWeight: 500,
  },
};
