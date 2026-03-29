import React from 'react'
import { Provider } from 'react-redux'
import { store } from '@/store/productStore'
import './styles/App.css'
import { ProductsPage } from '@/pages/ProductsPage'

/**
 * Main App Component
 */
function App() {
  return (
    <Provider store={store}>
      <div className="app">
        <ProductsPage />
      </div>
    </Provider>
  )
}

export default App
