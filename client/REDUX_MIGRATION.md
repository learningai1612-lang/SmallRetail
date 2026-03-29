# Redux Toolkit Migration Guide

## ✅ Migration Complete

The React client has been successfully migrated from **Zustand** to **Redux Toolkit** for centralized state management.

## 📊 What Changed

### Before (Zustand)
```typescript
// Old: Zustand store
const useProductStore = create<ProductStore>((set) => ({
  products: [],
  setProducts: (products) => set({ products }),
  // ...
}));

// Used directly in components
const { products, setProducts } = useProductStore();
```

### After (Redux Toolkit)
```typescript
// New: Redux store with slices
const store = configureStore({
  reducer: {
    products: productReducer,
  },
});

// Used with hooks in components
const dispatch = useAppDispatch();
const products = useAppSelector((state) => state.products.products);
dispatch(setProducts(newProducts));
```

## 📁 New Structure

```
client/src/store/
├── productStore.ts          # Redux store configuration
├── slices/
│   ├── productSlice.ts      # Product reducer and actions
│   └── index.ts            # Slice exports
└── hooks/
    └── useProducts.ts       # Custom hooks (updated for Redux)
```

## 🔑 Key Features

### Redux Store (`productStore.ts`)
- **configureStore** - Creates Redux store with Redux DevTools enabled
- **TypedUseSelectorHook** - Pre-typed `useAppSelector` hook for type safety
- **AppDispatch** type - Properly typed dispatch function

### Product Slice (`slices/productSlice.ts`)
Redux actions (reducers):
- `setProducts()` - Update products list
- `setSelectedProduct()` - Set currently selected product
- `setLoading()` - Set loading state
- `setError()` - Set error message
- `setPagination()` - Update pagination state
- `clearError()` - Clear error message
- `resetProducts()` - Reset to initial state

### State Shape
```typescript
{
  products: {
    products: Product[];           // Current product list
    selectedProduct: Product | null; // Selected product
    loading: boolean;               // Loading state
    error: string | null;          // Error message
    pagination: {
      pageNumber: number;
      pageSize: number;
      totalCount: number;
      totalPages: number;
    };
  }
}
```

## 🎣 Custom Hooks (Updated)

All hooks now use Redux dispatch/selectors instead of Zustand:

### useProducts(pageNumber, pageSize)
```typescript
const dispatch = useAppDispatch();
const products = useAppSelector((state) => state.products.products);
const loading = useAppSelector((state) => state.products.loading);
const error = useAppSelector((state) => state.products.error);

// Dispatch actions
dispatch(setLoading(true));
dispatch(setProducts(data));
```

### useProduct(id)
```typescript
const product = useAppSelector((state) => state.products.selectedProduct);
// Fetches and updates via dispatch
```

### useSearchProducts(searchTerm, category)
```typescript
const searchResults = useAppSelector((state) => state.products.products);
// Debounced search with dispatch-based state updates
```

## 📦 Dependencies

### Added
- `@reduxjs/toolkit` ^1.9.7 - Redux Toolkit for state management
- `react-redux` ^8.1.3 - React bindings for Redux

### Removed
- `zustand` ^4.4.7 - Old state management library

## 🔧 Installation & Setup

### 1. Install Dependencies
```bash
cd client
npm install
```

### 2. App Configuration
The app is pre-configured with the Redux Provider in `src/App.tsx`:

```typescript
import { Provider } from 'react-redux';
import { store } from '@/store/productStore';

function App() {
  return (
    <Provider store={store}>
      <div className="app">
        <ProductsPage />
      </div>
    </Provider>
  );
}
```

### 3. Use in Components
```typescript
import { useAppDispatch, useAppSelector } from '@/store/productStore';
import { setProducts, setLoading } from '@/store/slices/productSlice';

export const MyComponent = () => {
  const dispatch = useAppDispatch();
  const products = useAppSelector((state) => state.products.products);

  return (
    <div>
      {products.map((p) => (
        <ProductCard key={p.productId} product={p} />
      ))}
    </div>
  );
};
```

## 🚀 Running the Application

```bash
# Start development server
npm run dev

# Build for production
npm run build

# Type checking
npm run type-check
```

## 📚 Benefits of Redux Toolkit

✅ **Better DevTools Integration** - Redux DevTools allow time-travel debugging
✅ **Middleware Support** - Can add async actions with Redux Thunk
✅ **Immutability** - RTK uses Immer internally
✅ **Type Safety** - Full TypeScript support out of the box
✅ **Dev Experience** - Less boilerplate than traditional Redux
✅ **Performance** - Selector memoization prevents unnecessary renders
✅ **Scalability** - Better for multi-slice applications

## 🔍 Redux DevTools

To inspect Redux state and actions during development:

1. Install [Redux DevTools Extension](https://github.com/reduxjs/redux-devtools-extension) browser extension
2. Open DevTools in browser (F12)
3. Go to "Redux" tab
4. See all actions dispatched and state changes

## 📝 Adding New Features

### To Add a New Reducer Action:

1. **Update the slice** (`slices/productSlice.ts`):
```typescript
addNewAction: (state, action: PayloadAction<string>) => {
  // Update state
}
```

2. **Export the action**:
```typescript
export const { addNewAction } = productSlice.actions;
```

3. **Use in component**:
```typescript
const dispatch = useAppDispatch();
dispatch(addNewAction(value));
```

### To Add Multiple Slices:

1. Create `slices/orderSlice.ts`
2. Add to store in `productStore.ts`:
```typescript
export const store = configureStore({
  reducer: {
    products: productReducer,
    orders: orderReducer, // New slice
  },
});
```

3. Create hooks in respective hook files

## 🐛 Troubleshooting

### "Cannot find module '@reduxjs/toolkit'"
- Run `npm install`
- Verify `package.json` has the dependency

### State not updating
- Ensure you're using `useAppDispatch()` to get properly typed dispatch
- Check Redux DevTools to see if actions are being dispatched
- Verify component is wrapped with Redux `<Provider>`

### TypeScript errors
- Use `useAppSelector` (pre-typed) instead of raw `useSelector`
- Use `useAppDispatch` (pre-typed) instead of raw `useDispatch`
- Always add `PayloadAction<T>` type to reducer actions

## 📖 Learn More

- [Redux Toolkit Documentation](https://redux-toolkit.js.org/)
- [Redux Style Guide](https://redux.js.org/style-guide/style-guide)
- [React-Redux Hooks API](https://react-redux.js.org/api/hooks)
- [Redux DevTools Extension](https://github.com/reduxjs/redux-devtools-extension)

## ✅ Validation Checklist

- [x] Redux Toolkit added to package.json
- [x] React-Redux added to package.json
- [x] Zustand removed from package.json
- [x] Store configuration created (productStore.ts)
- [x] Product slice created (productSlice.ts)
- [x] App wrapped with Redux Provider
- [x] Hooks updated to use Redux (useAppDispatch, useAppSelector)
- [x] Components updated with Redux usage
- [x] TypeScript types defined
- [x] No unused imports
- [x] All errors fixed

## 🎯 Next Steps

1. Run `npm install` to install dependencies
2. Run `npm run dev` to start development server
3. Open Redux DevTools to verify store working
4. Test product fetching and state updates
5. Build additional slices as features expand
