import React from 'react';
import '../styles/Loading.css';

/**
 * Loading Spinner Component
 */
export const Loading: React.FC = () => (
  <div className="loading-container">
    <div className="spinner"></div>
    <p>Loading...</p>
  </div>
);

/**
 * Error Alert Component
 */
interface ErrorProps {
  message: string;
  onDismiss?: () => void;
}

export const ErrorAlert: React.FC<ErrorProps> = ({ message, onDismiss }) => (
  <div className="error-alert">
    <span className="error-icon">⚠️</span>
    <div className="error-content">
      <h4>Error</h4>
      <p>{message}</p>
    </div>
    {onDismiss && (
      <button className="error-dismiss" onClick={onDismiss}>
        ✕
      </button>
    )}
  </div>
);

/**
 * Empty State Component
 */
interface EmptyProps {
  message?: string;
}

export const EmptyState: React.FC<EmptyProps> = ({ message = 'No products found' }) => (
  <div className="empty-state">
    <div className="empty-icon">📦</div>
    <p className="empty-message">{message}</p>
  </div>
);
