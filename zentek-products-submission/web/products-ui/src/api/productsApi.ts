export type Product = {
  id: string;
  name: string;
  colour: string;
  price: number;
  sku?: string | null;
  createdAtUtc: string;
};

export type CreateProductInput = {
  name: string;
  colour: string;
  price: number;
  sku?: string;
};

export class ProductsApi {
  private readonly baseUrl: string;
  private readonly apiKey: string;

  constructor(baseUrl: string, apiKey: string) {
    this.baseUrl = baseUrl.replace(/\/$/, '');
    this.apiKey = apiKey;
  }

  async getProducts(): Promise<Product[]> {
    return this.get<Product[]>('/api/products');
  }

  async getProductsByColour(colour: string): Promise<Product[]> {
    return this.get<Product[]>(`/api/products/colour/${encodeURIComponent(colour)}`);
  }

  async createProduct(input: CreateProductInput): Promise<Product> {
    const response = await fetch(`${this.baseUrl}/api/products`, {
      method: 'POST',
      headers: this.headers(),
      body: JSON.stringify(input)
    });

    if (!response.ok) {
      throw new Error(await this.errorMessage(response));
    }

    return response.json();
  }

  private async get<T>(path: string): Promise<T> {
    const response = await fetch(`${this.baseUrl}${path}`, {
      headers: this.headers()
    });

    if (!response.ok) {
      throw new Error(await this.errorMessage(response));
    }

    return response.json();
  }

  private headers(): HeadersInit {
    return {
      'Content-Type': 'application/json',
      'X-Api-Key': this.apiKey
    };
  }

  private async errorMessage(response: Response): Promise<string> {
    const text = await response.text();
    return text || `Request failed with status ${response.status}`;
  }
}
