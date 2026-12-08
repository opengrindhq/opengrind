const { ApiError } = require('../errors');
const { OrderStatus, Refund } = require('../models');
const formats = require('../util/formats');
const { pageRequest, pageResponse } = require('../util/pages');

/** Reading orders, paying for them and cancelling them. */
class OrderService {
  constructor({ orders, orderLines, refunds, stockService, reservations, mapper, clock }) {
    Object.assign(this, { orders, orderLines, refunds, stockService, reservations, mapper, clock });
  }

  /** Every order, or those with one status (null for all), newest first. For the warehouse. */
  async list(status, page, size) {
    const request = pageRequest(page, size);
    const found = await this.orders.page({ status, offset: request.offset, limit: request.size });
    return this.summaries(request, found);
  }

  /** The signed-in customer's orders, newest first. */
  async mine(currentUser, page, size) {
    const customerId = currentUser.customerId();
    const request = pageRequest(page, size);
    const found = await this.orders.page({ customerId, offset: request.offset, limit: request.size });
    return this.summaries(request, found);
  }

  async get(currentUser, id) {
    return this.mapper.toResponse(await this.readable(currentUser, id));
  }

  /** The customer pays while the hold lasts; the stock then stays held until the order is picked. */
  async pay(currentUser, id, data) {
    const order = await this.find(id);
    if (!currentUser.owns(order)) throw ApiError.forbidden('not your order');
    if (order.status !== OrderStatus.RESERVED) {
      throw ApiError.conflict(`order ${order.number} is ${order.status}; only a reserved order can be paid`);
    }
    const now = this.clock.now();
    if (now >= order.reservedUntil) {
      throw ApiError.conflict(`the hold on order ${order.number} ran out at ${formats.instant(order.reservedUntil)}`);
    }
    order.markPaid(now, data.paymentReference.trim());
    await this.orders.save(order);
    return this.mapper.toResponse(order);
  }

  /**
   * The customer or a manager cancels an order that hasn't been picked. Its stock goes back on sale, and a paid
   * order is refunded in full.
   */
  async cancel(currentUser, id) {
    const order = await this.find(id);
    if (!currentUser.owns(order) && !currentUser.isManager) throw ApiError.forbidden('not your order');
    if (order.status !== OrderStatus.RESERVED && order.status !== OrderStatus.PAID) {
      throw ApiError.conflict(`order ${order.number} is ${order.status}; only a reserved or paid order can be cancelled`);
    }
    const now = this.clock.now();
    await this.stockService.release(await this.reservations.activeForOrders([order.id]));
    if (order.status === OrderStatus.PAID) {
      await this.refunds.insert(new Refund({ orderId: order.id, amountCents: order.totalCents, createdAt: now }));
    }
    order.cancel(now);
    await this.orders.save(order);
    return this.mapper.toResponse(order);
  }

  /** An order with its customer and lines; 404 if there is none. */
  async find(id) {
    const order = await this.orders.byId(id);
    if (!order) throw ApiError.notFound('order', id);
    return order;
  }

  /** The order, if the signed-in user may read it: its customer, or anyone on the staff. */
  async readable(currentUser, id) {
    const order = await this.find(id);
    if (!currentUser.isStaff && !currentUser.owns(order)) throw ApiError.forbidden('not your order');
    return order;
  }

  /** The page's summaries: the lines of all its orders are loaded at once. */
  async summaries(request, found) {
    const ids = found.items.map((o) => o.id);
    const lines = ids.length ? await this.orderLines.forOrders(ids) : [];
    const byOrder = new Map();
    for (const line of lines) {
      if (!byOrder.has(line.orderId)) byOrder.set(line.orderId, []);
      byOrder.get(line.orderId).push(line);
    }
    return pageResponse(request, found.total,
      found.items.map((o) => this.mapper.toSummary(o, byOrder.get(o.id) ?? [])));
  }
}

module.exports = { OrderService };
