import axios, { AxiosInstance, AxiosError, AxiosResponse } from 'axios';
import { ApiResponse, Product, PaginatedProductResponse, CreateProductRequest, UpdateProductRequest } from '@/types';

/**
 * API Client for ProductService
 */
class ProductApiClient {
  private client: AxiosInstance;

  constructor(baseURL: string = 'http://localhost:5000/api/v1') {
    this.client = axios.create({
      baseURL,
      timeout: 10000,
      headers: {
        'Content-Type': 'application/json',
      },
    });

    // Response interceptor for error handling
    this.client.interceptors.response.use(
      (response: AxiosResponse) => response,
      (error: AxiosError) => {
        console.error('API Error:', error.response?.data || error.message);
        throw error;
      }
    );
  }


  /**
   * Get all products with pagination
   */
  async getProducts(pageNumber: number = 1, pageSize: number = 10): Promise<ApiResponse<PaginatedProductResponse>> {
    try {
      const response = await this.client.get<ApiResponse<PaginatedProductResponse>>('/products', {
        params: { pageNumber, pageSize },
      });
      return response.data;
    } catch (error) {
      throw this.handleError(error);
    }
  }

  /**
   * Get product by ID
   */
  async getProductById(id: string): Promise<ApiResponse<Product>> {
    try {
      const response = await this.client.get<ApiResponse<Product>>(`/products/${id}`);
      return response.data;
    } catch (error) {
      throw this.handleError(error);
    }
  }

  /**
   * Get product by SKU
   */
  async getProductBySku(sku: string): Promise<ApiResponse<Product>> {
    try {
      const response = await this.client.get<ApiResponse<Product>>(`/products/sku/${sku}`);
      return response.data;
    } catch (error) {
      throw this.handleError(error);
    }
  }

  /**
   * Search products
   */
  async searchProducts(searchTerm: string, category?: string): Promise<ApiResponse<Product[]>> {
    try {
      const response = await this.client.get<ApiResponse<Product[]>>('/products/search', {
        params: { term: searchTerm, category },
      });
      return response.data;
    } catch (error) {
      throw this.handleError(error);
    }
  }

  /**
   * Create a new product
   */
  async createProduct(request: CreateProductRequest): Promise<ApiResponse<Product>> {
    try {
      const response = await this.client.post<ApiResponse<Product>>('/products', request);
      return response.data;
    } catch (error) {
      throw this.handleError(error);
    }
  }

  /**
   * Update an existing product
   */
  async updateProduct(id: string, request: UpdateProductRequest): Promise<ApiResponse<Product>> {
    try {
      const response = await this.client.put<ApiResponse<Product>>(`/products/${id}`, request);
      return response.data;
    } catch (error) {
      throw this.handleError(error);
    }
  }

  /**
   * Delete a product (soft delete)
   */
  async deleteProduct(id: string): Promise<void> {
    try {
      await this.client.delete(`/products/${id}`);
    } catch (error) {
      throw this.handleError(error);
    }
  }

  /**
   * Handle API errors
   */
  private handleError(error: unknown): Error {
    if (axios.isAxiosError(error)) {
      const message = (error.response?.data as any)?.message || error.message;
      const status = error.response?.status;
      return new Error(`[${status}] ${message}`);
    }
    return new Error('An unknown error occurred');
  }
}

export const productApi = new ProductApiClient();
