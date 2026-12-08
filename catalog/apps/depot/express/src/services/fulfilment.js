const { ApiError } = require('../errors');
const { OrderStatus } = require('../models');
const formats = require('../util/formats');

/** The warehouse floor: what to pick, picking it, and sending it off. */
class FulfilmentService {
  constructor({ orders, reservations, orderService, stockService, mapper, clock }) {
    Object.assign(this, { orders, reservations, orderService, stockService, mapper, clock });
  }

  /** Paid orders, the longest-waiting first, each with the shelves to pick from. */
  async queue() {
    const paid = await this.orders.paidQueue();
    if (!paid.length) return [];
    const held = new Map();
    for (const r of await this.reservations.activeForOrders(paid.map((o) => o.id))) {
      const orderId = r.orderLine.orderId;
      if (!held.has(orderId)) held.set(orderId, []);
      held.get(orderId).push(r);
    }
    return paid.map((o) => ({
      orderId: o.id,
      number: o.number,
      customerName: o.customer.fullName,
      paidAt: formats.instant(o.paidAt),
      picks: (held.get(o.id) ?? []).map((r) => ({
        lineId: r.orderLine.id, sku: r.orderLine.product.sku, name: r.orderLine.product.name,
        locationCode: r.stock.location.code, quantity: r.quantity,
      })),
    }));
  }

  /** Takes a paid order's goods off their shelves. */
  async pick(currentUser, id) {
    const order = await this.orderService.find(id);
    if (order.status !== OrderStatus.PAID) {
      throw ApiError.conflict(`order ${order.number} is ${order.status}; only a paid order can be picked`);
    }
    await this.stockService.fulfil(await this.reservations.activeForOrders([order.id]));
    order.markPicked(this.clock.now(), currentUser.userId);
    await this.orders.save(order);
    return this.mapper.toResponse(order);
  }

  async ship(id, data) {
    const order = await this.orderService.find(id);
    if (order.status !== OrderStatus.PICKED) {
      throw ApiError.conflict(`order ${order.number} is ${order.status}; only a picked order can be shipped`);
    }
    order.markShipped(this.clock.now(), data.carrier.trim(), data.trackingCode.trim());
    await this.orders.save(order);
    return this.mapper.toResponse(order);
  }
}

module.exports = { FulfilmentService };
