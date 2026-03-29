# Smart Retail - React Client

Complete React 18 + TypeScript client for the Smart Retail ProductService API.

## 📋 Project Structure

```
client/
├── src/
│   ├── components/           # Reusable React components
│   │   ├── ProductCard.tsx   # Individual product card display
│   │   ├── SearchBar.tsx     # Search and filter interface
│   │   ├── Pagination.tsx    # Pagination controls
│   │   └── index.ts          # Loading, ErrorAlert, EmptyState components
│   ├── pages/
│   │   └── ProductsPage.tsx  # Main products browsing page
│   ├── hooks/
│   │   └── useProducts.ts    # Custom hooks (useProducts, useProduct, useSearchProducts)
│   ├── services/
│   │   └── productApi.ts     # Axios API client with 7 ProductService endpoints
│   ├── store/
│   │   └── productStore.ts   # Zustand state management
│   ├── types/
│   │   └── index.ts          # TypeScript interfaces matching backend API
│   ├── styles/               # CSS modules (global, component, page styles)
│   ├── App.tsx               # Root app component
│   └── main.tsx              # React entry point
├── index.html                # HTML template
├── package.json              # NPM dependencies
├── tsconfig.json             # TypeScript configuration (strict mode)
├── tsconfig.node.json        # TypeScript config for Vite
├── vite.config.ts            # Vite build configuration
└── README.md                 # This file
```

## 🚀 Quick Start

### Prerequisites
- Node.js 18+ LTS
- npm or yarn
- ProductService running on `http://localhost:5000`

### Installation

```bash
# Install dependencies
npm install

# Start development server
npm run dev

# Build for production
npm run build

# Preview production build
npm run preview

# Run type checking
npm run type-check

# Lint code
npm run lint
```

Development server runs on `http://localhost:3000` with hot module reloading.

## 🏗️ Architecture

### Component Hierarchy

```
App
└── ProductsPage
    ├── SearchBar
    ├── ErrorAlert (conditional)
    ├── Loading (conditional)
    ├── EmptyState (conditional)
    ├── products-grid
    │   └── ProductCard[] (repeated)
    └── Pagination
```

### Data Flow

1. **ProductsPage** fetches products via `useProducts()` hook or search via `useSearchProducts()`
2. **API Client** (`productApi.ts`) makes HTTP requests to ProductService API
3. **Zustand Store** centralizes product state management
4. **Custom Hooks** manage component-level state and side effects
5. **Components** render UI based on loading/error/data states

### State Management

**Zustand Store** (`productStore.ts`):
- `products[]` - Current product list
- `selectedProduct` - Currently selected product
- `loading` - Loading state
- `error` - Error message
- `pagination` - Page metadata (currentPage, pageSize, totalCount)

**Component State** (`ProductsPage.tsx`):
- `pageNumber` - Current page for pagination
- `pageSize` - Items per page (default: 10)
- `searchTerm` - Current search query
- `category` - Selected category filter

### API Integration

**ProductApiClient** (`services/productApi.ts`) provides:
- `getProducts(pageNumber, pageSize)` - GET /api/v1/products
- `getProductById(id)` - GET /api/v1/products/{id}
- `getProductBySku(sku)` - GET /api/v1/products/sku/{sku}
- `searchProducts(searchTerm, category?)` - GET /api/v1/products/search
- `createProduct(request)` - POST /api/v1/products
- `updateProduct(id, request)` - PUT /api/v1/products/{id}
- `deleteProduct(id)` - DELETE /api/v1/products/{id}

All methods handle errors consistently and log to console.

### Custom Hooks

**useProducts(pageNumber, pageSize)**
- Fetches paginated products on mount and dependency changes
- Manages loading/error states
- Updates Zustand store
- Returns: `{ products, loading, error }`

**useProduct(id)**
- Fetches single product by ID
- Handles null ID (skips fetch)
- Returns: `{ product, loading, error }`

**useSearchProducts(searchTerm, category?)**
- Implements 300ms debounce timer (prevents API flood)
- Clears results when search term becomes empty
- Returns: `{ searchResults, loading, error }`

## 🎨 Styling

### Design System

CSS variables defined in `src/styles/index.css`:
- **Colors**: Primary (#2563eb), Secondary (#10b981), Danger (#ef4444), Warning (#f59e0b)
- **Shadows**: Small, medium, large with consistent depth
- **Spacing**: Based on rem units (consistent scale)
- **Transitions**: 0.3s ease for smooth interactions

### Responsive Design

- **Desktop (1024px+)**: 4+ column grid
- **Tablet (768-1023px)**: 2-3 column grid
- **Mobile (< 768px)**: Single column layout

All components are fully responsive with mobile-first design.

## 🔌 API Backend Configuration

### Development

Vite dev server configured with proxy in `vite.config.ts`:
```typescript
proxy: {
  '/api': {
    target: 'http://localhost:5000',
    changeOrigin: true,
    pathRewrite: { '^/api': '/api/v1' },
  }
}
```

This allows:
- Frontend: `GET /api/products`
- Backend: `GET http://localhost:5000/api/v1/products`

### Production

Update baseURL in `src/services/productApi.ts`:
```typescript
const baseURL = process.env.REACT_APP_API_URL || 'https://your-api-domain.azurewebsites.net/api/v1';
```

## 📦 Dependencies

### Core
- **React 18.2.0** - UI framework
- **React DOM 18.2.0** - DOM rendering
- **React Router 6.20.0** - Client-side routing (ready for multi-page)

### State & Data
- **Zustand 4.4.7** - Lightweight state management
- **Axios 1.6.5** - HTTP client
- **TypeScript 5.3.3** - Type safety

### Build & Dev
- **Vite 5.0.8** - Lightning-fast build tool
- **ESLint 8.55.0** - Code linting
- **@vitejs/plugin-react** - React Fast Refresh

## 🔧 Development Tips

### Adding Features

1. **New Component**:
   - Create in `src/components/`
   - Export from `src/components/index.ts`
   - Add component styles in `src/styles/ComponentName.css`

2. **New Page**:
   - Create in `src/pages/`
   - Add route in React Router configuration (in App.tsx)

3. **New Hook**:
   - Create in `src/hooks/`
   - Export from `src/hooks/index.ts`

4. **API Method**:
   - Add to `ProductApiClient` in `src/services/productApi.ts`
   - Update types in `src/types/index.ts` if needed

### TypeScript Strict Mode

All files use TypeScript strict mode with:
- `strict: true`
- `noImplicitAny: true`
- `strictNullChecks: true`
- `strictFunctionTypes: true`

Ensure all props and return types are explicitly typed.

### Path Aliases

Use path aliases for cleaner imports:
```typescript
// Instead of: import ProductCard from '../../../components/ProductCard'
import { ProductCard } from '@/components/index';

// Aliases available:
// @/* → src/*
// @components/* → src/components/*
// @pages/* → src/pages/*
// @hooks/* → src/hooks/*
// @services/* → src/services/*
// @store/* → src/store/*
// @types/* → src/types/*
```

## 🐛 Troubleshooting

### "Cannot GET /api/products"
- Ensure ProductService is running on `http://localhost:5000`
- Check Vite proxy configuration in `vite.config.ts`
- Verify backend API is responding: `curl http://localhost:5000/api/v1/products`

### TypeScript Errors
- Run `npm run type-check` to identify type issues
- All props must be explicitly typed
- Check `src/types/index.ts` matches backend API responses

### Missing Data
- Open browser DevTools Network tab
- Check API response status and payload
- Look for error messages in browser console

### CORS Issues
- Development: Vite proxy should handle this
- Production: Configure CORS in ProductService (`ServiceExtensions.cs`)

## 📚 Next Steps

### Features to Build
- [ ] Product create/edit modal with form validation
- [ ] Product detail page with related products
- [ ] Shopping cart functionality
- [ ] Wishlist/favorites
- [ ] User authentication with Azure AD
- [ ] Order management dashboard
- [ ] Admin inventory management

### Performance Optimizations
- [ ] Code splitting for route-based lazy loading
- [ ] Image optimization and lazy loading
- [ ] Memoization with React.memo for ProductCard
- [ ] Caching strategies (React Query or SWR)
- [ ] Service Worker for offline support

### Testing
- [ ] Vitest for unit tests
- [ ] React Testing Library for component tests
- [ ] Cypress for E2E testing

### Deployment
- [ ] Build and test production bundle
- [ ] Deploy to Azure Static Web Apps
- [ ] Configure GitHub Actions CI/CD
- [ ] Set environment variables for production API

## 📖 Related Documentation

- [ProductService API Documentation](../services/ProductService/API_SPECIFICATION.md)
- [ProductService Architecture Guide](../services/ProductService/ARCHITECTURE.md)
- [Project Architecture Overview](../ARCHITECTURE.md)

## 📝 License

Part of the Smart Retail microservices platform.
