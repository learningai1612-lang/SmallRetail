import React, { useState } from 'react';
import '../styles/SearchBar.css';

interface SearchBarProps {
  onSearch: (searchTerm: string, category?: string) => void;
  isLoading?: boolean;
}

/**
 * Search Bar Component
 * Allows users to search products and filter by category
 */
export const SearchBar: React.FC<SearchBarProps> = ({ onSearch, isLoading }) => {
  const [searchTerm, setSearchTerm] = useState('');
  const [category, setCategory] = useState('');

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    onSearch(searchTerm, category || undefined);
  };

  const handleReset = () => {
    setSearchTerm('');
    setCategory('');
    onSearch('');
  };

  return (
    <form className="search-bar" onSubmit={handleSearch}>
      <div className="search-inputs">
        <input
          type="text"
          placeholder="Search products by name or description..."
          value={searchTerm}
          onChange={(e) => setSearchTerm(e.target.value)}
          disabled={isLoading}
          className="search-input"
        />

        <select
          value={category}
          onChange={(e) => setCategory(e.target.value)}
          disabled={isLoading}
          className="category-select"
        >
          <option value="">All Categories</option>
          <option value="Electronics">Electronics</option>
          <option value="Clothing">Clothing</option>
          <option value="Books">Books</option>
          <option value="Home">Home & Garden</option>
          <option value="Sports">Sports</option>
        </select>
      </div>

      <div className="search-actions">
        <button type="submit" disabled={isLoading} className="search-btn">
          {isLoading ? 'Searching...' : 'Search'}
        </button>
        <button type="button" onClick={handleReset} disabled={isLoading} className="reset-btn">
          Reset
        </button>
      </div>
    </form>
  );
};
