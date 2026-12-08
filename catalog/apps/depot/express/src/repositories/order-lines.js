const { OrderLine, Product } = require('../models');
const { byId, unique } = require('./rows');

class OrderLineRepository {
  constructor(store) {
    this.table = store.orderLines;
    this.products = store.products;
  }

  /** The lines of many orders, each with its product, in line order. */
  async forOrders(orderIds) {
    const wanted = new Set(orderIds);
    const lines = this.table.where((l) => wanted.has(l.orderId));
    if (!lines.length) return [];
    const products = byId(this.products.getMany(unique(lines.map((l) => l.productId))));
    return lines.map((l) => new OrderLine({ ...l, product: new Product(products.get(l.productId)) }));
  }
}

module.exports = { OrderLineRepository };
