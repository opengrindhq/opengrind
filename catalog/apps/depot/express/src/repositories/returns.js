const { Order, OrderLine, Product, ReturnLine, ReturnRequest, ReturnStatus } = require('../models');
const { byId, columns, sum, unique } = require('./rows');

const newestFirst = (a, b) => b.requestedAt - a.requestedAt || b.id - a.id;

/** Returns and their lines. */
class ReturnRequestRepository {
  constructor(store) {
    this.table = store.returns;
    this.lines = store.returnLines;
    this.orders = store.orders;
    this.orderLines = store.orderLines;
    this.products = store.products;
  }

  /** A return with its order (and the order's lines) and its own lines, each with its order line and product. */
  async byId(id) {
    const row = this.table.get(id);
    if (!row) return null;
    const order = this.orders.get(row.orderId);
    const orderLines = this.orderLines.where((l) => l.orderId === row.orderId);
    const products = orderLines.length
      ? byId(this.products.getMany(unique(orderLines.map((l) => l.productId)))) : new Map();
    const onOrder = new Map(orderLines.map((l) => [l.id,
      new OrderLine({ ...l, product: new Product(products.get(l.productId)) })]));
    return new ReturnRequest({
      ...row,
      order: new Order({ ...order, lines: [...onOrder.values()] }),
      lines: this.lines.where((l) => l.returnId === id)
        .map((l) => new ReturnLine({ ...l, orderLine: onOrder.get(l.orderLineId) })),
    });
  }

  /** One page of returns, newest first, optionally only those with one status, each with its order (no lines). */
  async page({ status = null, offset, limit }) {
    const found = this.table.where((r) => status === null || r.status === status).sort(newestFirst);
    const page = found.slice(offset, offset + limit);
    const orders = page.length ? byId(this.orders.getMany(unique(page.map((r) => r.orderId)))) : new Map();
    return {
      items: page.map((row) => new ReturnRequest({ ...row, order: new Order(orders.get(row.orderId)) })),
      total: found.length,
    };
  }

  /** Every return of an order, with its lines (without their order lines). */
  async forOrder(orderId) {
    const returns = this.table.where((r) => r.orderId === orderId);
    if (!returns.length) return [];
    const ids = new Set(returns.map((r) => r.id));
    const lines = this.lines.where((l) => ids.has(l.returnId));
    return returns.map((r) => new ReturnRequest({ ...r,
      lines: lines.filter((l) => l.returnId === r.id).map((l) => new ReturnLine(l)) }));
  }

  /** How many units of an order line the returns with one of these statuses hold. */
  async sumQuantity(orderLineId, statuses) {
    const open = new Set(this.table.where((r) => statuses.includes(r.status)).map((r) => r.id));
    return sum(this.lines.where((l) => l.orderLineId === orderLineId && open.has(l.returnId)), (l) => l.quantity);
  }

  /** Units of an order line that its returns already cover. */
  async alreadyReturned(orderLineId) {
    return this.sumQuantity(orderLineId, [ReturnStatus.REQUESTED, ReturnStatus.REFUNDED]);
  }

  /** Writes a new return and its lines; the return and each line get their ids. */
  async insert(returnRequest) {
    returnRequest.id = this.table.insert(columns(returnRequest, ['order', 'lines'])).id;
    for (const line of returnRequest.lines) {
      line.returnId = returnRequest.id;
      line.id = this.lines.insert(columns(line, ['orderLine'])).id;
    }
    return returnRequest;
  }

  /** Saves a return and its lines. */
  async save(returnRequest) {
    this.table.update(columns(returnRequest, ['order', 'lines']));
    for (const line of returnRequest.lines) this.lines.update(columns(line, ['orderLine']));
    return returnRequest;
  }
}

module.exports = { ReturnRequestRepository };
