const { Order, OrderLine, OrderStatus, Product, User } = require('../models');
const { byId, columns, sum, unique } = require('./rows');

const JOINED = ['customer', 'lines'];

const newestFirst = (a, b) => b.placedAt - a.placedAt || b.id - a.id;
const longestPaidFirst = (a, b) => a.paidAt - b.paidAt || a.id - b.id;

/** Orders. Saving an order saves its own row; its lines are written once, when it is placed. */
class OrderRepository {
  constructor(store) {
    this.table = store.orders;
    this.lines = store.orderLines;
    this.users = store.users;
    this.products = store.products;
  }

  /** An order with its customer and its lines, each with its product. */
  async byId(id) {
    const row = this.table.get(id);
    if (!row) return null;
    const lines = this.lines.where((l) => l.orderId === id);
    const products = lines.length ? byId(this.products.getMany(unique(lines.map((l) => l.productId)))) : new Map();
    return new Order({
      ...row,
      customer: new User(this.users.get(row.customerId)),
      lines: lines.map((l) => new OrderLine({ ...l, product: new Product(products.get(l.productId)) })),
    });
  }

  /**
   * One page of orders, newest first, with their customers (not their lines), and how many there are in all.
   * `status` and `customerId` narrow it when they aren't null.
   */
  async page({ status = null, customerId = null, offset, limit }) {
    const found = this.table
      .where((o) => (status === null || o.status === status) && (customerId === null || o.customerId === customerId))
      .sort(newestFirst);
    return { items: this.withCustomers(found.slice(offset, offset + limit)), total: found.length };
  }

  /** Paid orders waiting to be picked, the longest-waiting first, with their customers. */
  async paidQueue() {
    return this.withCustomers(this.table.where((o) => o.status === OrderStatus.PAID).sort(longestPaidFirst));
  }

  /** Every order with this status, without customers or lines. */
  async withStatus(status) {
    return this.table.where((o) => o.status === status).map((row) => new Order(row));
  }

  /** Orders paid in [from, to), whatever happened to them since, and what they came to: `{orders, revenueCents}`. */
  async salesBetween(from, to) {
    const paid = this.table.where((o) => o.paidAt !== null && o.paidAt >= from && o.paidAt < to);
    return { orders: paid.length, revenueCents: sum(paid, (o) => o.totalCents) };
  }

  /** Writes a new order and its lines; the order and each line get their ids. */
  async insert(order) {
    const row = this.table.insert(columns(order, JOINED));
    order.id = row.id;
    for (const line of order.lines) {
      line.orderId = order.id;
      line.id = this.lines.insert(columns(line, ['product'])).id;
    }
    return order;
  }

  async save(order) {
    this.table.update(columns(order, JOINED));
    return order;
  }

  withCustomers(rows) {
    if (!rows.length) return [];
    const customers = byId(this.users.getMany(unique(rows.map((o) => o.customerId))));
    return rows.map((row) => new Order({ ...row, customer: new User(customers.get(row.customerId)) }));
  }
}

module.exports = { OrderRepository };
