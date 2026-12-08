const { ApiError } = require('../errors');
const { OrderStatus, Refund, ReturnRequest, ReturnStatus } = require('../models');
const { addDays } = require('../util/dates');
const formats = require('../util/formats');
const { pageRequest, pageResponse } = require('../util/pages');

/**
 * Customers sending goods back, and the warehouse receiving them: what can be sold again goes back on a shelf, and
 * the customer gets back what they paid for what they returned.
 */
class ReturnService {
  constructor({ returns, refunds, orderService, stockService, settings, clock }) {
    Object.assign(this, { returns, refunds, orderService, stockService, settings, clock });
  }

  /**
   * A customer asks to send back some units of a shipped order, within the return window. A unit already on its
   * way back or refunded can't be returned again.
   */
  async request(currentUser, data) {
    const order = await this.orderService.find(data.orderId);
    if (!currentUser.owns(order)) throw ApiError.forbidden('not your order');
    if (order.status !== OrderStatus.SHIPPED) {
      throw ApiError.conflict(`order ${order.number} is ${order.status}; only a shipped order can be returned`);
    }
    const now = this.clock.now();
    const windowEnds = addDays(order.shippedAt, this.settings.returnWindowDays);
    if (now > windowEnds) {
      throw ApiError.conflict(`the return window for order ${order.number} closed on ${formats.day(windowEnds)}`);
    }
    const onOrder = new Map(order.lines.map((l) => [l.id, l]));
    const wanted = new Map();
    data.lines.forEach((line, i) => {
      if (!onOrder.has(line.lineId)) {
        throw ApiError.badRequest(`lines[${i}].lineId: line ${line.lineId} is not on order ${order.number}`);
      }
      wanted.set(line.lineId, (wanted.get(line.lineId) ?? 0) + line.quantity);
    });
    const created = new ReturnRequest({ orderId: order.id, order, reason: data.reason.trim(), requestedAt: now });
    for (const [lineId, quantity] of wanted) {
      const line = onOrder.get(lineId);
      const left = line.quantity - await this.returns.alreadyReturned(line.id);
      if (quantity > left) {
        throw ApiError.conflict(`only ${left} of ${line.product.sku} on order ${order.number} can still be returned`);
      }
      created.addLine(line, quantity);
    }
    return toResponse(await this.returns.insert(created));
  }

  /** Returns for the managers, newest first, optionally only those with one status (null for all). */
  async list(status, page, size) {
    const request = pageRequest(page, size);
    const found = await this.returns.page({ status, offset: request.offset, limit: request.size });
    return pageResponse(request, found.total, found.items.map((r) => ({
      id: r.id, orderId: r.order.id, orderNumber: r.order.number, status: r.status, reason: r.reason,
      requestedAt: formats.instant(r.requestedAt), refundCents: r.refundCents,
    })));
  }

  async get(currentUser, id) {
    const found = await this.find(id);
    if (!currentUser.isManager && !currentUser.owns(found.order)) throw ApiError.forbidden('not your return');
    return toResponse(found);
  }

  /**
   * The parcel has arrived. Each line is restocked unless it was found unfit to sell, and the customer is refunded
   * for every unit, fit or not. Shipping is refunded too once every unit of the order has come back.
   * `data` is null when the request had no body.
   */
  async receive(id, data) {
    const found = await this.find(id);
    requireRequested(found);
    const resellable = new Map();
    const inspections = data?.lines ?? [];
    inspections.forEach((inspection, i) => {
      if (!found.lines.some((l) => l.orderLineId === inspection.lineId)) {
        throw ApiError.badRequest(`lines[${i}].lineId: line ${inspection.lineId} is not on return ${found.id}`);
      }
      resellable.set(inspection.lineId, inspection.resellable);
    });

    let refund = 0;
    for (const line of found.lines) {
      const ordered = line.orderLine;
      const fit = resellable.get(ordered.id) ?? true;
      line.inspected(fit);
      if (fit) await this.stockService.restock(ordered.product, line.quantity);
      refund += line.quantity * ordered.unitPriceCents;
    }
    const { order } = found;
    if (await this.everyUnitBack(order, found)) refund += order.shippingCents;
    const now = this.clock.now();
    await this.refunds.insert(new Refund({ orderId: order.id, returnId: found.id, amountCents: refund, createdAt: now }));
    found.refunded(now, refund);
    await this.returns.save(found);
    return toResponse(found);
  }

  /** A manager turns a return down; its units may then be returned again. */
  async reject(id, data) {
    const found = await this.find(id);
    requireRequested(found);
    found.reject(this.clock.now(), data.note.trim());
    await this.returns.save(found);
    return toResponse(found);
  }

  /** Whether, with this return, every unit of the order has been refunded. */
  async everyUnitBack(order, receiving) {
    const back = new Map();
    for (const r of await this.returns.forOrder(order.id)) {
      if (r.status === ReturnStatus.REFUNDED || r.id === receiving.id) {
        for (const l of r.lines) back.set(l.orderLineId, (back.get(l.orderLineId) ?? 0) + l.quantity);
      }
    }
    return order.lines.every((l) => (back.get(l.id) ?? 0) >= l.quantity);
  }

  async find(id) {
    const found = await this.returns.byId(id);
    if (!found) throw ApiError.notFound('return', id);
    return found;
  }
}

function requireRequested(found) {
  if (found.status !== ReturnStatus.REQUESTED) {
    throw ApiError.conflict(`return ${found.id} is already ${found.status}`);
  }
}

function toResponse(r) {
  return {
    id: r.id,
    orderId: r.order.id,
    orderNumber: r.order.number,
    status: r.status,
    reason: r.reason,
    requestedAt: formats.instant(r.requestedAt),
    closedAt: formats.instant(r.closedAt),
    note: r.note,
    refundCents: r.refundCents,
    lines: r.lines.map((l) => ({
      lineId: l.orderLine.id, sku: l.orderLine.product.sku, quantity: l.quantity,
      unitPriceCents: l.orderLine.unitPriceCents, resellable: l.resellable,
    })),
  };
}

module.exports = { ReturnService };
