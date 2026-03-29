import { useEffect } from 'react';
import { useAppDispatch, useAppSelector } from '@/store/productStore';
import {
  setProducts,
  setSelectedProduct,
  setLoading,
  setError,
  setPagination,
} from '@/store/slices/productSlice';
import { productApi } from '@/services/productApi';
import { Product } from '@/types';

/**
 * Custom hook for fetching product list
 */
export const useProducts = (pageNumber: number = 1, pageSize: number = 10) => {
  const dispatch = useAppDispatch();
  const products = useAppSelector((state) => state.products.products);
  const loading = useAppSelector((state) => state.products.loading);
  const error = useAppSelector((state) => state.products.error);

  useEffect(() => {
    const fetchProducts = async () => {
      dispatch(setLoading(true));
      dispatch(setError(null));
      try {
        const response = await productApi.getProducts(pageNumber, pageSize);
        if (response.success && response.data) {
          dispatch(setProducts(response.data.items));
          dispatch(
            setPagination({
              pageNumber: response.data.pageNumber,
              pageSize: response.data.pageSize,
              totalCount: response.data.totalCount,
              totalPages: response.data.totalPages,
            })
          );
        } else {
          dispatch(setError(response.error?.message || 'Failed to fetch products'));
        }
      } catch (err) {
        dispatch(setError(err instanceof Error ? err.message : 'An error occurred'));
      } finally {
        dispatch(setLoading(false));
      }
    };

    fetchProducts();
  }, [pageNumber, pageSize, dispatch]);

  return { products, loading, error };
};

/**
 * Custom hook for fetching a single product by ID
 */
export const useProduct = (id: string | null) => {
  const dispatch = useAppDispatch();
  const product = useAppSelector((state) => state.products.selectedProduct);
  const loading = useAppSelector((state) => state.products.loading);
  const error = useAppSelector((state) => state.products.error);

  useEffect(() => {
    if (!id) return;

    const fetchProduct = async () => {
      dispatch(setLoading(true));
      dispatch(setError(null));
      try {
        const response = await productApi.getProductById(id);
        if (response.success && response.data) {
          dispatch(setSelectedProduct(response.data));
        } else {
          dispatch(setError(response.error?.message || 'Failed to fetch product'));
        }
      } catch (err) {
        dispatch(setError(err instanceof Error ? err.message : 'An error occurred'));
      } finally {
        dispatch(setLoading(false));
      }
    };

    fetchProduct();
  }, [id, dispatch]);

  return { product, loading, error };
};

/**
 * Custom hook for searching products
 */
export const useSearchProducts = (searchTerm: string, category?: string) => {
  const dispatch = useAppDispatch();
  const searchResults = useAppSelector((state) => state.products.products);
  const loading = useAppSelector((state) => state.products.loading);
  const error = useAppSelector((state) => state.products.error);

  useEffect(() => {
    if (!searchTerm.trim()) {
      dispatch(setProducts([]));
      return;
    }

    const performSearch = async () => {
      dispatch(setLoading(true));
      dispatch(setError(null));
      try {
        const response = await productApi.searchProducts(searchTerm, category);
        if (response.success && response.data) {
          dispatch(setProducts(response.data));
        } else {
          dispatch(setError(response.error?.message || 'Search failed'));
        }
      } catch (err) {
        dispatch(setError(err instanceof Error ? err.message : 'An error occurred'));
      } finally {
        dispatch(setLoading(false));
      }
    };

    const debounceTimer = setTimeout(performSearch, 300);
    return () => clearTimeout(debounceTimer);
  }, [searchTerm, category, dispatch]);

  return { searchResults, loading, error };
};

