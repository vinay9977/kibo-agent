import React from 'react';
import { ChatMessage as ChatMessageType } from '../../types';
import { OrderCard } from '../OrderCard';
import { Bot, User } from 'lucide-react';

interface ChatMessageProps {
  message: ChatMessageType;
}

export const ChatMessage: React.FC<ChatMessageProps> = ({ message }) => {
  const isUser = message.role === 'user';

  return (
    <div style={{ ...styles.wrapper, justifyContent: isUser ? 'flex-end' : 'flex-start' }}>
      {!isUser && (
        <div style={styles.avatar}>
          <Bot size={18} color="#6366f1" />
        </div>
      )}
      <div style={{ maxWidth: message.order ? '460px' : '75%' }}>
        <div
          style={{
            ...styles.bubble,
            ...(isUser ? styles.userBubble : styles.assistantBubble),
          }}
        >
          <p style={styles.text}>{message.text}</p>
        </div>

        {/* Render OrderCard inline if this message includes order data */}
        {message.order && <OrderCard order={message.order} />}

        {/* Confirmation prompt styling */}
        {message.type === 'confirmation' && !message.order && (
          <div style={styles.confirmHint}>
            Type <strong>Yes</strong> or <strong>No</strong> to respond
          </div>
        )}

        <span style={{ ...styles.time, textAlign: isUser ? 'right' : 'left' }}>
          {message.timestamp.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })}
        </span>
      </div>
      {isUser && (
        <div style={{ ...styles.avatar, ...styles.userAvatar }}>
          <User size={18} color="#ffffff" />
        </div>
      )}
    </div>
  );
};

const styles: Record<string, React.CSSProperties> = {
  wrapper: {
    display: 'flex',
    gap: '10px',
    alignItems: 'flex-start',
    marginBottom: '16px',
    animation: 'fadeIn 0.3s ease',
  },
  avatar: {
    width: '36px',
    height: '36px',
    borderRadius: '50%',
    display: 'flex',
    alignItems: 'center',
    justifyContent: 'center',
    backgroundColor: '#eef2ff',
    flexShrink: 0,
  },
  userAvatar: {
    backgroundColor: '#6366f1',
  },
  bubble: {
    padding: '10px 14px',
    borderRadius: '16px',
    fontSize: '14px',
    lineHeight: '1.5',
  },
  userBubble: {
    backgroundColor: '#6366f1',
    color: '#ffffff',
    borderBottomRightRadius: '4px',
  },
  assistantBubble: {
    backgroundColor: '#f1f5f9',
    color: '#1e293b',
    borderBottomLeftRadius: '4px',
  },
  text: {
    margin: 0,
    whiteSpace: 'pre-wrap',
    wordBreak: 'break-word',
  },
  time: {
    display: 'block',
    fontSize: '11px',
    color: '#94a3b8',
    marginTop: '4px',
    paddingLeft: '4px',
    paddingRight: '4px',
  },
  confirmHint: {
    marginTop: '6px',
    padding: '6px 12px',
    background: '#fffbeb',
    border: '1px solid #fde68a',
    borderRadius: '8px',
    fontSize: '12px',
    color: '#92400e',
  },
};
