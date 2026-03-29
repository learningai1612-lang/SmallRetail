import React from 'react';
import '../styles/Pagination.css';

interface PaginationProps {
  currentPage: number;
  totalPages: number;
  onPageChange: (page: number) => void;
  isLoading?: boolean;
}

/**
 * Pagination Component
 * Handles navigation between pages
 */
export const Pagination: React.FC<PaginationProps> = ({ currentPage, totalPages, onPageChange, isLoading }) => {
  const getPageNumbers = () => {
    const pages = [];
    const maxVisible = 5;
    const half = Math.floor(maxVisible / 2);

    let start = Math.max(1, currentPage - half);
    let end = Math.min(totalPages, start + maxVisible - 1);

    if (end - start + 1 < maxVisible) {
      start = Math.max(1, end - maxVisible + 1);
    }

    for (let i = start; i <= end; i++) {
      pages.push(i);
    }

    return pages;
  };

  const pages = getPageNumbers();

  return (
    <div className="pagination">
      <button
        onClick={() => onPageChange(currentPage - 1)}
        disabled={currentPage === 1 || isLoading}
        className="pagination-btn prev-btn"
      >
        Previous
      </button>

      {currentPage > pages[0] && (
        <>
          <button onClick={() => onPageChange(1)} disabled={isLoading} className="pagination-btn page-btn">
            1
          </button>
          {currentPage > pages[0] + 1 && <span className="pagination-dots">...</span>}
        </>
      )}

      {pages.map((page) => (
        <button
          key={page}
          onClick={() => onPageChange(page)}
          disabled={isLoading}
          className={`pagination-btn page-btn ${page === currentPage ? 'active' : ''}`}
        >
          {page}
        </button>
      ))}

      {currentPage < pages[pages.length - 1] && (
        <>
          {currentPage < pages[pages.length - 1] - 1 && <span className="pagination-dots">...</span>}
          <button onClick={() => onPageChange(totalPages)} disabled={isLoading} className="pagination-btn page-btn">
            {totalPages}
          </button>
        </>
      )}

      <button
        onClick={() => onPageChange(currentPage + 1)}
        disabled={currentPage === totalPages || isLoading}
        className="pagination-btn next-btn"
      >
        Next
      </button>
    </div>
  );
};
