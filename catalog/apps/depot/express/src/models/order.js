/**
 * RESERVED: placed, stock held, waiting for payment until the hold runs out. PAID: waiting to be picked. PICKED: on
 * the packing bench. SHIPPED: gone. CANCELLED by the customer or the warehouse before picking; EXPIRED when the hold
 * ran out unpaid.
 */
const OrderStatus = Object.freeze({
  RESERVED: 'RESERVED',
  PAID: 'PAID',
  PICKED: 'PICKED',
  SHIPPED: 'SHIPPED',
  CANCELLED: 'CANCELLED',
  EXPIRED: 'EXPIRED',
});

/** One product on an order, at the price it was sold for. `product` is read with it and isn't saved. */
class OrderLine {
  constructor({ id = null, orderId = null, productId, quantity, unitPriceCents, product = null }) {
    Object.assign(this, { id, orderId, productId, quantity, unitPriceCents, product });
  }

  get lineTotalCents() {
    return this.quantity * this.unitPriceCents;
  }
}

/**
 * A customer's order. Amounts are in cents and are fixed when the order is placed. The ship-to address is copied
 * onto the order, so a customer's later moves don't change where it went. `customer` and `lines` are read with it;
 * the order's own row is saved without them.
 */
class Order {
  constructor({ id = null, number = null, customerId, status = OrderStatus.RESERVED, placedAt, reservedUntil = null,
    paidAt = null, paymentReference = null, cancelledAt = null, pickedAt = null, pickedBy = null, shippedAt = null,
    carrier = null, trackingCode = null, shipName, shipLine1, shipCity, shipPostalCode, subtotalCents = 0,
    shippingCents = 0, totalCents = 0, customer = null, lines = [] }) {
    // reservedUntil is until when the stock is held for an unpaid order; null once it is paid.
    Object.assign(this, { id, number, customerId, status, placedAt, reservedUntil, paidAt, paymentReference,
      cancelledAt, pickedAt, pickedBy, shippedAt, carrier, trackingCode, shipName, shipLine1, shipCity,
      shipPostalCode, subtotalCents, shippingCents, totalCents, customer, lines });
  }

  addLine(product, quantity, unitPriceCents) {
    const line = new OrderLine({ orderId: this.id, productId: product.id, quantity, unitPriceCents, product });
    this.lines.push(line);
    return line;
  }

  setTotals(subtotalCents, shippingCents) {
    this.subtotalCents = subtotalCents;
    this.shippingCents = shippingCents;
    this.totalCents = subtotalCents + shippingCents;
  }

  assignNumber() {
    this.number = `D-${1000 + this.id}`;
  }

  holdUntil(until) {
    this.reservedUntil = until;
  }

  markPaid(at, reference) {
    this.status = OrderStatus.PAID;
    this.paidAt = at;
    this.paymentReference = reference;
    this.reservedUntil = null;
  }

  cancel(at) {
    this.status = OrderStatus.CANCELLED;
    this.cancelledAt = at;
    this.reservedUntil = null;
  }

  expire() {
    this.status = OrderStatus.EXPIRED;
    this.reservedUntil = null;
  }

  markPicked(at, pickerId) {
    this.status = OrderStatus.PICKED;
    this.pickedAt = at;
    this.pickedBy = pickerId;
  }

  markShipped(at, carrier, trackingCode) {
    this.status = OrderStatus.SHIPPED;
    this.shippedAt = at;
    this.carrier = carrier;
    this.trackingCode = trackingCode;
  }
}

module.exports = { OrderStatus, Order, OrderLine };
