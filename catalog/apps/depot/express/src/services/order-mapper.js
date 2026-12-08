const formats = require('../util/formats');

/** Orders as the API shows them. */
class OrderMapper {
  /** A whole order: it needs its customer and its lines, each with its product. */
  toResponse(order) {
    return {
      id: order.id,
      number: order.number,
      status: order.status,
      customerId: order.customer.id,
      customerName: order.customer.fullName,
      placedAt: formats.instant(order.placedAt),
      reservedUntil: formats.instant(order.reservedUntil),
      paidAt: formats.instant(order.paidAt),
      cancelledAt: formats.instant(order.cancelledAt),
      pickedAt: formats.instant(order.pickedAt),
      shippedAt: formats.instant(order.shippedAt),
      carrier: order.carrier,
      trackingCode: order.trackingCode,
      shipTo: { name: order.shipName, line1: order.shipLine1, city: order.shipCity, postalCode: order.shipPostalCode },
      lines: order.lines.map((l) => ({
        id: l.id, productId: l.product.id, sku: l.product.sku, name: l.product.name, quantity: l.quantity,
        unitPriceCents: l.unitPriceCents, lineTotalCents: l.lineTotalCents,
      })),
      subtotalCents: order.subtotalCents,
      shippingCents: order.shippingCents,
      totalCents: order.totalCents,
    };
  }

  /** An order in a list, built from the order and its lines. */
  toSummary(order, lines) {
    return {
      id: order.id,
      number: order.number,
      status: order.status,
      customerName: order.customer.fullName,
      placedAt: formats.instant(order.placedAt),
      itemCount: lines.reduce((total, l) => total + l.quantity, 0),
      totalCents: order.totalCents,
      lines: lines.map((l) => ({ sku: l.product.sku, quantity: l.quantity })),
    };
  }
}

module.exports = { OrderMapper };
