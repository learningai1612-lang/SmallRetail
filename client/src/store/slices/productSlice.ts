import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import { Product } from '@/types';

interface PaginationState {
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

interface ProductState {
  products: Product[];
  selectedProduct: Product | null;
  loading: boolean;
  error: string | null;
  pagination: PaginationState;
}

const initialState: ProductState = {
  products: [],
  selectedProduct: null,
  loading: false,
  error: null,
  pagination: {
    pageNumber: 1,
    pageSize: 10,
    totalCount: 0,
    totalPages: 0,
  },
};

/**
 * Redux Toolkit slice for product state management
 */
const productSlice = createSlice({
  name: 'products',
  initialState,
  reducers: {
    setProducts: (state: ProductState, action: PayloadAction<Product[]>) => {
      state.products = action.payload;
    },
    setSelectedProduct: (state: ProductState, action: PayloadAction<Product | null>) => {
      state.selectedProduct = action.payload;
    },
    setLoading: (state: ProductState, action: PayloadAction<boolean>) => {
      state.loading = action.payload;
    },
    setError: (state: ProductState, action: PayloadAction<string | null>) => {
      state.error = action.payload;
    },
    setPagination: (state: ProductState, action: PayloadAction<Partial<PaginationState>>) => {
      state.pagination = { ...state.pagination, ...action.payload };
    },
    clearError: (state: ProductState) => {
      state.error = null;
    },
    resetProducts: (state: ProductState) => {
      state.products = [];
      state.selectedProduct = null;
      state.pagination = initialState.pagination;
    },
  },
});

export const {
  setProducts,
  setSelectedProduct,
  setLoading,
  setError,
  setPagination,
  clearError,
  resetProducts,
} = productSlice.actions;

export default productSlice.reducer;
