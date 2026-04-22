import type { Product } from '../api/productsApi';

type ProductTableProps = {
  products: Product[];
};

export function ProductTable({ products }: ProductTableProps) {
  return (
    <div className="card table-card">
      <div className="table-header">
        <div>
          <p className="eyebrow">Inventory</p>
          <h2>Products</h2>
        </div>
        <span>{products.length} item{products.length === 1 ? '' : 's'}</span>
      </div>

      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>Name</th>
              <th>Colour</th>
              <th>SKU</th>
              <th className="right">Price</th>
            </tr>
          </thead>
          <tbody>
            {products.map(product => (
              <tr key={product.id}>
                <td>{product.name}</td>
                <td><span className="pill">{product.colour}</span></td>
                <td>{product.sku || '-'}</td>
                <td className="right">${product.price.toFixed(2)}</td>
              </tr>
            ))}
            {products.length === 0 && (
              <tr>
                <td colSpan={4} className="empty">No products found.</td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
}
