class Category {
  constructor({ id = null, name }) {
    Object.assign(this, { id, name });
  }
}

/**
 * Something the shop sells. The price is in cents and is what a new order pays; an order line keeps the price it
 * was sold at. A product that is no longer sold is made inactive, never deleted, because old orders point at it.
 * `category` is read with it and isn't saved.
 */
class Product {
  constructor({ id = null, sku, name, categoryId, priceCents, active = true, category = null }) {
    Object.assign(this, { id, sku, name, categoryId, priceCents, active, category });
  }

  update(name, category, priceCents, active) {
    this.name = name;
    this.categoryId = category.id;
    this.category = category;
    this.priceCents = priceCents;
    this.active = active;
  }
}

module.exports = { Category, Product };
