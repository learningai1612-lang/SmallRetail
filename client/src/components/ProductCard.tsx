import React, { useState } from 'react';
import { Product } from '@/types';
import '../styles/ProductCard.css';

interface ProductCardProps {
  product: Product;
  onEdit?: (product: Product) => void;
  onDelete?: (productId: string) => void;
}

/**
 * Product Card Component
 * Displays individual product information
 */
export const ProductCard: React.FC<ProductCardProps> = ({ product, onEdit, onDelete }: ProductCardProps) => {
  const [showActions, setShowActions] = useState(false);

  return (
    <div className="product-card" onMouseEnter={() => setShowActions(true)} onMouseLeave={() => setShowActions(false)}>
      {product.imageUrl && <img src={product.imageUrl} alt={product.name} className="product-image" />}

      <div className="product-info">
        <h3 className="product-name">{product.name}</h3>
        <p className="product-category">{product.category}</p>
        <p className="product-description">{product.description}</p>

        <div className="product-details">
          <div className="price-section">
            <span className="price">${product.price.toFixed(2)}</span>
            {product.costPrice > 0 && <span className="profit-margin">Margin: ${product.profitMargin.toFixed(2)}</span>}
          </div>

          <div className="stock-section">
            <span className={`stock ${product.isAvailable ? 'available' : 'unavailable'}`}>
              {product.stockQuantity > 0 ? `In Stock (${product.stockQuantity})` : 'Out of Stock'}
            </span>
            <span className={`status ${product.status.toLowerCase()}`}>{product.status}</span>
          </div>
        </div>

        <div className="product-meta">
          <span className="sku">SKU: {product.sku}</span>
          <span className="created">Created: {new Date(product.createdAt).toLocaleDateString()}</span>
        </div>
      </div>

      {showActions && (
        <div className="product-actions">
          {onEdit && (
            <button className="action-btn edit-btn" onClick={() => onEdit(product)}>
              Edit
            </button>
          )}
          {onDelete && (
            <button className="action-btn delete-btn" onClick={() => onDelete(product.productId)}>
              Delete
            </button>
          )}
        </div>
      )}
    </div>
  );
};
