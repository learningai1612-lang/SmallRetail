/**
 * Product API Types
 */

export interface Product {
  productId: string;
  name: string;
  description: string;
  category: string;
  price: number;
  costPrice: number;
  stockQuantity: number;
  sku: string;
  imageUrl?: string;
  status: ProductStatus;
  profitMargin: number;
  isAvailable: boolean;
  createdAt: string;
  updatedAt: string;
  createdBy?: string;
  updatedBy?: string;
}

export enum ProductStatus {
  Active = 'Active',
  Inactive = 'Inactive',
  Archived = 'Archived',
  Discontinued = 'Discontinued',
}

export interface CreateProductRequest {
  name: string;
  description: string;
  category: string;
  price: number;
  costPrice: number;
  stockQuantity: number;
  sku: string;
  imageUrl?: string;
}

export interface UpdateProductRequest {
  name: string;
  description: string;
  price: number;
  stockQuantity: number;
}

export interface PaginatedProductResponse {
  items: Product[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface ApiResponse<T> {
  success: boolean;
  data?: T;
  message?: string;
  error?: ErrorResponse;
}

export interface ErrorResponse {
  message: string;
  code?: string;
  errors?: Record<string, string[]>;
  timestamp: string;
  traceId?: string;
}

export interface ProductSearchDto {
  searchTerm?: string;
  category?: string;
  minPrice?: number;
  maxPrice?: number;
  inStock?: boolean;
  pageNumber: number;
  pageSize: number;
}
