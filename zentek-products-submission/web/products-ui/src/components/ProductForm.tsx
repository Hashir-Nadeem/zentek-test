import { FormEvent, useState } from 'react';
import type { CreateProductInput } from '../api/productsApi';

type ProductFormProps = {
  isSaving: boolean;
  onCreate: (input: CreateProductInput) => Promise<void>;
};

export function ProductForm({ isSaving, onCreate }: ProductFormProps) {
  const [name, setName] = useState('');
  const [colour, setColour] = useState('');
  const [price, setPrice] = useState('');
  const [sku, setSku] = useState('');

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    await onCreate({
      name,
      colour,
      price: Number(price),
      sku: sku.trim() || undefined
    });

    setName('');
    setColour('');
    setPrice('');
    setSku('');
  }

  return (
    <form className="card form" onSubmit={submit}>
      <div>
        <p className="eyebrow">Create</p>
        <h2>Add product</h2>
      </div>

      <label>
        Product name
        <input value={name} onChange={event => setName(event.target.value)} placeholder="Travel bottle" required />
      </label>

      <label>
        Colour
        <input value={colour} onChange={event => setColour(event.target.value)} placeholder="Blue" required />
      </label>

      <label>
        Price
        <input value={price} onChange={event => setPrice(event.target.value)} placeholder="19.99" type="number" step="0.01" min="0.01" required />
      </label>

      <label>
        SKU
        <input value={sku} onChange={event => setSku(event.target.value)} placeholder="Optional" />
      </label>

      <button type="submit" disabled={isSaving}>{isSaving ? 'Saving...' : 'Save product'}</button>
    </form>
  );
}
