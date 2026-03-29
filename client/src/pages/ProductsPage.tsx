import React, { useState } from 'react';
import { useProducts } from '@/hooks/useProducts';
import { useSearchProducts } from '@/hooks/useProducts';
import { ProductCard, SearchBar, Pagination, Loading, ErrorAlert, EmptyState } from '@/components/index';
import '../styles/ProductsPage.css';

/**
 * Products Page
 * Main page for browsing and managing products
 */
export const ProductsPage: React.FC = () => {
  const [pageNumber, setPageNumber] = useState(1);
  const [pageSize] = useState(10);
  const [searchTerm, setSearchTerm] = useState('');
  const [category, setCategory] = useState<string>();

  // Fetch products or search results
  const { products, loading, error } = useProducts(pageNumber, pageSize);
  const { searchResults, loading: searchLoading, error: searchError } = useSearchProducts(searchTerm, category);

  // Use search results if search term exists, otherwise use paginated products
  const displayProducts = searchTerm ? searchResults : products;
  const isLoading = searchTerm ? searchLoading : loading;
  const displayError = searchTerm ? searchError : error;

  const handleSearch = (term: string, cat?: string) => {
    setSearchTerm(term);
    setCategory(cat);
    setPageNumber(1);
  };

  const handlePageChange = (newPage: number) => {
    setPageNumber(newPage);
    window.scrollTo({ top: 0, behavior: 'smooth' });
  };

  const handleEdit = (product: any) => {
    console.log('Edit product:', product);
    // TODO: Implement edit functionality
  };

  const handleDelete = (productId: string) => {
    console.log('Delete product:', productId);
    // TODO: Implement delete functionality
  };

  return (
    <div className="products-page">
      <div className="page-header">
        <h1>🛍️ Smart Retail - Product Catalog</h1>
        <p>Browse and manage your product inventory</p>
      </div>

      <SearchBar onSearch={handleSearch} isLoading={isLoading} />

      {displayError && <ErrorAlert message={displayError} />}

      {isLoading ? (
        <Loading />
      ) : displayProducts.length === 0 ? (
        <EmptyState message={searchTerm ? 'No products match your search' : 'No products found'} />
      ) : (
        <>
          <div className="products-grid">
            {displayProducts.map((product) => (
              <ProductCard
                key={product.productId}
                product={product}
                onEdit={handleEdit}
                onDelete={handleDelete}
              />
            ))}
          </div>

          {!searchTerm && (
            <Pagination
              currentPage={pageNumber}
              totalPages={Math.ceil(products.length / pageSize) || 1}
              onPageChange={handlePageChange}
              isLoading={isLoading}
            />
          )}
        </>
      )}
    </div>
  );
};
