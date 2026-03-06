import { describe, it, expect } from 'vitest';
import { render, screen } from '@testing-library/react';
import { ChatMessage } from '../components/Chat/ChatMessage';
import { ChatMessage as ChatMessageType } from '../types';

describe('ChatMessage', () => {
  it('renders user message text', () => {
    const msg: ChatMessageType = {
      id: '1',
      role: 'user',
      text: 'Pull up order #101',
      type: 'text',
      timestamp: new Date(),
    };

    render(<ChatMessage message={msg} />);
    expect(screen.getByText('Pull up order #101')).toBeInTheDocument();
  });

  it('renders assistant text message', () => {
    const msg: ChatMessageType = {
      id: '2',
      role: 'assistant',
      text: 'Here are the details for Order ORD-101.',
      type: 'text',
      timestamp: new Date(),
    };

    render(<ChatMessage message={msg} />);
    expect(screen.getByText('Here are the details for Order ORD-101.')).toBeInTheDocument();
  });

  it('renders OrderCard inline for order-type messages', () => {
    const msg: ChatMessageType = {
      id: '3',
      role: 'assistant',
      text: 'Here are the details.',
      type: 'order',
      order: {
        orderId: 'ORD-101',
        customerName: 'Alice Johnson',
        status: 'Pending',
        total: 124.99,
        items: ['Wireless Mouse'],
      },
      timestamp: new Date(),
    };

    render(<ChatMessage message={msg} />);
    expect(screen.getByText('ORD-101')).toBeInTheDocument();
    expect(screen.getByText('Alice Johnson')).toBeInTheDocument();
    expect(screen.getByText('Wireless Mouse')).toBeInTheDocument();
  });

  it('shows confirmation hint for confirmation-type messages', () => {
    const msg: ChatMessageType = {
      id: '4',
      role: 'assistant',
      text: 'Are you sure you want to cancel Order ORD-101?',
      type: 'confirmation',
      pendingAction: 'cancel:ORD-101',
      timestamp: new Date(),
    };

    render(<ChatMessage message={msg} />);
    expect(screen.getByText('Yes')).toBeInTheDocument();
    expect(screen.getByText('No')).toBeInTheDocument();
  });

  it('displays timestamp', () => {
    const now = new Date();
    const msg: ChatMessageType = {
      id: '5',
      role: 'user',
      text: 'Hello',
      type: 'text',
      timestamp: now,
    };

    render(<ChatMessage message={msg} />);
    const timeString = now.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
    expect(screen.getByText(timeString)).toBeInTheDocument();
  });
});
