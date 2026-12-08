const { ApiError } = require('../errors');
const { Product } = require('../models');
const { pageRequest, pageResponse } = require('../util/pages');

/** What the shop sells. */
class CatalogService {
  constructor({ categories, products, stock }) {
    Object.assign(this, { categories, products, stock });
  }

  async listCategories() {
    const counts = await this.categories.activeProductCounts();
    return (await this.categories.allByName())
      .map((c) => ({ id: c.id, name: c.name, productCount: counts.get(c.id) ?? 0 }));
  }

  /** Products on sale by name, with how many of each can still be ordered. */
  async search(categoryId, text, page, size) {
    const wanted = text == null || text.trim() === '' ? null : text.trim();
    const request = pageRequest(page, size);
    const found = await this.products.search({ categoryId, text: wanted, offset: request.offset, limit: request.size });
    const available = found.items.length
      ? await this.stock.availableForAll(found.items.map((p) => p.id)) : new Map();
    return pageResponse(request, found.total, found.items.map((p) => toResponse(p, available.get(p.id) ?? 0)));
  }

  async get(id) {
    const product = await this.find(id);
    return toResponse(product, await this.stock.availableFor(id));
  }

  async create(data) {
    if (await this.products.bySku(data.sku)) throw ApiError.conflict(`SKU ${data.sku} is taken`);
    const category = await this.category(data.categoryId);
    const product = await this.products.insert(new Product({
      sku: data.sku, name: data.name.trim(), categoryId: category.id, priceCents: data.priceCents,
    }));
    product.category = category;
    return toResponse(product, 0);
  }

  /** A new price applies to orders placed from now on; orders already placed keep theirs. */
  async update(id, data) {
    const product = await this.find(id);
    product.update(data.name.trim(), await this.category(data.categoryId), data.priceCents, data.active);
    await this.products.save(product);
    return toResponse(product, await this.stock.availableFor(id));
  }

  async find(id) {
    const product = await this.products.withCategory(id);
    if (!product) throw ApiError.notFound('product', id);
    return product;
  }

  async category(id) {
    const category = await this.categories.byId(id);
    if (!category) throw ApiError.badRequest(`categoryId: no category ${id}`);
    return category;
  }
}

/** `available` is how many can still be ordered across every shelf. */
function toResponse(product, available) {
  return {
    id: product.id, sku: product.sku, name: product.name, categoryId: product.category.id,
    categoryName: product.category.name, priceCents: product.priceCents, active: product.active, available,
  };
}

module.exports = { CatalogService };
