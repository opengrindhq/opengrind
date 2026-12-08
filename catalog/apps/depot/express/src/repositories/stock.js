const { Location, Product, Stock } = require('../models');
const { byCode } = require('./locations');
const { byId, columns, sum, unique } = require('./rows');

const JOINED = ['product', 'location'];

function compare(a, b) {
  return a < b ? -1 : a > b ? 1 : 0;
}

/** Stock per product and shelf. */
class StockRepository {
  constructor(store) {
    this.table = store.stock;
    this.products = store.products;
    this.locations = store.locations;
  }

  /** The product's shelves in pick order (by location code), each with its location. */
  async shelvesFor(productId) {
    const rows = this.table.where((s) => s.productId === productId);
    const locations = rows.length ? byId(this.locations.getMany(unique(rows.map((s) => s.locationId)))) : new Map();
    return rows
      .map((row) => new Stock({ ...row, location: new Location(locations.get(row.locationId)) }))
      .sort((a, b) => byCode(a.location, b.location));
  }

  async byProductAndLocation(productId, locationId) {
    const row = this.table.find((s) => s.productId === productId && s.locationId === locationId);
    return row && new Stock(row);
  }

  /** How many of a product can still be sold: what is on its shelves less what is held for orders. */
  async availableFor(productId) {
    return sum(this.table.where((s) => s.productId === productId), (s) => s.onHand - s.reserved);
  }

  /** availableFor() for many products in one access, by product id. A product with no shelf is left out. */
  async availableForAll(productIds) {
    const wanted = new Set(productIds);
    const available = new Map();
    for (const s of this.table.where((row) => wanted.has(row.productId))) {
      available.set(s.productId, (available.get(s.productId) ?? 0) + s.onHand - s.reserved);
    }
    return available;
  }

  /** Every shelf, or one product's, with the product and the location, by SKU and then location code. */
  async listing(productId) {
    const rows = this.table.where((s) => productId == null || s.productId === productId);
    const products = byId(this.products.where((p) => productId == null || p.id === productId));
    const locations = byId(this.locations.where());
    return rows
      .map((row) => new Stock({ ...row, product: new Product(products.get(row.productId)),
        location: new Location(locations.get(row.locationId)) }))
      .sort((a, b) => compare(a.product.sku, b.product.sku) || byCode(a.location, b.location));
  }

  /** Products whose stock that can still be sold is at or below the threshold, by SKU: `{productId, sku, name,
   * available}`. A product with no shelf has none. */
  async lowStock(threshold) {
    const available = new Map();
    for (const s of this.table.where()) {
      available.set(s.productId, (available.get(s.productId) ?? 0) + s.onHand - s.reserved);
    }
    return this.products.where()
      .map((p) => ({ productId: p.id, sku: p.sku, name: p.name, available: available.get(p.id) ?? 0 }))
      .filter((row) => row.available <= threshold)
      .sort((a, b) => compare(a.sku, b.sku));
  }

  async insert(stock) {
    return new Stock({ ...this.table.insert(columns(stock, JOINED)), product: stock.product,
      location: stock.location });
  }

  async save(stock) {
    this.table.update(columns(stock, JOINED));
    return stock;
  }
}

module.exports = { StockRepository };
