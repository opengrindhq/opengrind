const { ApiError } = require('../errors');
const { Order } = require('../models');
const { addMs } = require('../util/dates');

/**
 * Placing an order: price it, check there is enough of everything, and hold the stock until the customer pays or
 * the hold runs out.
 */
class CheckoutService {
  constructor({ orders, products, users, stockService, mapper, settings, clock }) {
    Object.assign(this, { orders, products, users, stockService, mapper, settings, clock });
  }

  async checkout(customerId, data) {
    const now = this.clock.now();
    const customer = await this.users.byId(customerId);
    if (!customer) throw ApiError.unauthorized('authentication required');
    const to = data.shipTo;
    const order = new Order({
      customerId, customer, placedAt: now, shipName: to.name.trim(), shipLine1: to.line1.trim(),
      shipCity: to.city.trim(), shipPostalCode: to.postalCode.trim(),
    });

    for (const [productId, quantity] of merged(data.lines)) {
      const product = await this.products.byId(productId);
      if (!product || !product.active) throw ApiError.badRequest(`product ${productId} is not for sale`);
      const available = await this.stockService.available(product.id);
      if (quantity > available) throw ApiError.conflict(`not enough ${product.sku} in stock: ${available} left`);
      order.addLine(product, quantity, product.priceCents);
    }

    const subtotal = order.lines.reduce((total, line) => total + line.lineTotalCents, 0);
    order.setTotals(subtotal, this.shippingFor(subtotal));
    order.holdUntil(addMs(now, this.settings.reservationHoldMs));
    await this.orders.insert(order);
    order.assignNumber();
    await this.orders.save(order);
    for (const line of order.lines) {
      await this.stockService.reserve(line, now);
    }
    return this.mapper.toResponse(order);
  }

  /** Shipping is free once the goods come to the threshold. */
  shippingFor(subtotalCents) {
    return subtotalCents >= this.settings.shippingFreeFromCents ? 0 : this.settings.shippingFeeCents;
  }
}

/** The quantities by product, in the order the products first appear. Two lines of one product add up. */
function merged(lines) {
  const wanted = new Map();
  for (const line of lines) {
    wanted.set(line.productId, (wanted.get(line.productId) ?? 0) + line.quantity);
  }
  return wanted;
}

module.exports = { CheckoutService };
