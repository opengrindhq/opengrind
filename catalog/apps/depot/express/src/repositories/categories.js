const { Category } = require('../models');

const byName = (a, b) => (a.name < b.name ? -1 : a.name > b.name ? 1 : a.id - b.id);

class CategoryRepository {
  constructor(store) {
    this.table = store.categories;
    this.products = store.products;
  }

  async allByName() {
    return this.table.where().sort(byName).map((row) => new Category(row));
  }

  async byId(id) {
    const row = this.table.get(id);
    return row && new Category(row);
  }

  /** How many products each category has on sale, by category id; a category with none is left out. */
  async activeProductCounts() {
    const counts = new Map();
    for (const product of this.products.where((p) => p.active)) {
      counts.set(product.categoryId, (counts.get(product.categoryId) ?? 0) + 1);
    }
    return counts;
  }
}

module.exports = { CategoryRepository };
