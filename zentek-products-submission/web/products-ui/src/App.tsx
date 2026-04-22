import { useEffect, useMemo, useState } from 'react';
import { ProductsApi, type CreateProductInput, type Product } from './api/productsApi';
import { ProductForm } from './components/ProductForm';
import { ProductTable } from './components/ProductTable';
import './styles.css';

const defaultApiUrl = import.meta.env.VITE_PRODUCTS_API_URL || 'http://localhost:5088';
const defaultApiKey = import.meta.env.VITE_PRODUCTS_API_KEY || 'local-dev-api-key';

export default function App() {
  const [apiUrl, setApiUrl] = useState(defaultApiUrl);
  const [apiKey, setApiKey] = useState(defaultApiKey);
  const [colourFilter, setColourFilter] = useState('');
  const [products, setProducts] = useState<Product[]>([]);
  const [message, setMessage] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const [isSaving, setIsSaving] = useState(false);

  const api = useMemo(() => new ProductsApi(apiUrl, apiKey), [apiUrl, apiKey]);

  useEffect(() => {
    loadProducts();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  async function loadProducts() {
    setIsLoading(true);
    setMessage('');

    try {
      const result = colourFilter.trim()
        ? await api.getProductsByColour(colourFilter.trim())
        : await api.getProducts();

      setProducts(result);
    } catch (error) {
      setMessage(error instanceof Error ? error.message : 'Could not load products.');
    } finally {
      setIsLoading(false);
    }
  }

  async function createProduct(input: CreateProductInput) {
    setIsSaving(true);
    setMessage('');

    try {
      await api.createProduct(input);
      setMessage('Product created successfully.');
      await loadProducts();
    } catch (error) {
      setMessage(error instanceof Error ? error.message : 'Could not save product.');
    } finally {
      setIsSaving(false);
    }
  }

  return (
    <main className="shell">
      <section className="hero">
        <div>
          <p className="eyebrow">Zentek coding test</p>
          <h1>Products service dashboard</h1>
          <p className="lead">A small React client consuming the secured Products API.</p>
        </div>
      </section>

      <section className="card settings">
        <label>
          API URL
          <input value={apiUrl} onChange={event => setApiUrl(event.target.value)} />
        </label>
        <label>
          API key
          <input value={apiKey} onChange={event => setApiKey(event.target.value)} />
        </label>
        <label>
          Colour filter
          <input value={colourFilter} onChange={event => setColourFilter(event.target.value)} placeholder="Try blue, red, black..." />
        </label>
        <button type="button" onClick={loadProducts} disabled={isLoading}>{isLoading ? 'Loading...' : 'Load products'}</button>
      </section>

      {message && <div className="notice">{message}</div>}

      <section className="grid">
        <ProductForm isSaving={isSaving} onCreate={createProduct} />
        <ProductTable products={products} />
      </section>
    </main>
  );
}
