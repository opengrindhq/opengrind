const { Category, Product } = require('../models');
const { byId, columns, unique } = require('./rows');

const byName = (a, b) => (a.name < b.name ? -1 : a.name > b.name ? 1 : a.id - b.id);

class ProductRepository {
  constructor(store) {
    this.table = store.products;
    this.categories = store.categories;
  }

  /** A product without its category. */
  async byId(id) {
    const row = this.table.get(id);
    return row && new Product(row);
  }

  /** A product with its category. */
  async withCategory(id) {
    const row = this.table.get(id);
    return row && new Product({ ...row, category: new Category(this.categories.get(row.categoryId)) });
  }

  async bySku(sku) {
    const row = this.table.find((p) => p.sku === sku);
    return row && new Product(row);
  }

  /**
   * One page of the products on sale, by name, optionally in one category and matching a search text in their name
   * or SKU (either filter may be null), with their categories; and how many match in all.
   */
  async search({ categoryId, text, offset, limit }) {
    const found = this.table
      .where((p) => p.active && (categoryId == null || p.categoryId === categoryId) &&
        (text == null || p.name.toLowerCase().includes(text.toLowerCase()) ||
          p.sku.toLowerCase().includes(text.toLowerCase())))
      .sort(byName);
    const page = found.slice(offset, offset + limit);
    const categories = page.length ? byId(this.categories.getMany(unique(page.map((p) => p.categoryId)))) : new Map();
    return {
      items: page.map((row) => new Product({ ...row, category: new Category(categories.get(row.categoryId)) })),
      total: found.length,
    };
  }

  async insert(product) {
    return new Product(this.table.insert(columns(product, ['category'])));
  }

  async save(product) {
    return new Product({ ...this.table.update(columns(product, ['category'])), category: product.category });
  }
}

module.exports = { ProductRepository };
