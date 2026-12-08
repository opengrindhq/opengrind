const { ApiError } = require('../errors');
const { Reservation, Stock } = require('../models');

/** The shelves: what is on them, what is held for orders, and corrections to the counts. */
class StockService {
  constructor({ stock, locations, products, reservations, log }) {
    Object.assign(this, { stock, locations, products, reservations, log });
  }

  async listLocations() {
    return (await this.locations.allByCode()).map((l) => ({ id: l.id, code: l.code, description: l.description }));
  }

  async listing(productId) {
    return (await this.stock.listing(productId)).map(toResponse);
  }

  /** How many of a product can still be ordered. */
  async available(productId) {
    return this.stock.availableFor(productId);
  }

  /**
   * Holds an order line's quantity on the product's shelves, in pick order: as much as each shelf can spare, then
   * the next shelf. The caller has checked that there is enough.
   */
  async reserve(line, now) {
    let remaining = line.quantity;
    for (const shelf of await this.stock.shelvesFor(line.productId)) {
      if (remaining === 0) break;
      const take = Math.min(shelf.available(), remaining);
      if (take <= 0) continue;
      shelf.reserve(take);
      await this.stock.save(shelf);
      await this.reservations.insert(new Reservation({
        orderLineId: line.id, stockId: shelf.id, quantity: take, createdAt: now,
      }));
      remaining -= take;
    }
    if (remaining > 0) this.log.warn(`order line ${line.id} is ${remaining} short on the shelves`);
  }

  /** Frees the stock of a cancelled or expired order's reservations. */
  async release(reservations) {
    for (const reservation of reservations) {
      reservation.release();
      await this.reservations.save(reservation);
      await this.stock.save(reservation.stock);
    }
  }

  /** Takes a picked order's reserved units off their shelves. */
  async fulfil(reservations) {
    for (const reservation of reservations) {
      reservation.fulfil();
      await this.reservations.save(reservation);
      await this.stock.save(reservation.stock);
    }
  }

  /** Goods coming back in a state to be sold again go onto the product's first shelf. */
  async restock(product, quantity) {
    const shelves = await this.stock.shelvesFor(product.id);
    const shelf = shelves.length ? shelves[0] : await this.stock.insert(new Stock({
      productId: product.id, locationId: (await this.locations.allByCode())[0].id, onHand: 0,
    }));
    shelf.adjust(quantity);
    await this.stock.save(shelf);
  }

  async adjust(data) {
    if (data.delta === 0) throw ApiError.badRequest('delta: must not be 0');
    const product = await this.products.byId(data.productId);
    if (!product) throw ApiError.badRequest(`productId: no product ${data.productId}`);
    const location = await this.locations.byId(data.locationId);
    if (!location) throw ApiError.badRequest(`locationId: no location ${data.locationId}`);
    const found = await this.stock.byProductAndLocation(product.id, location.id);
    const shelf = found ?? new Stock({ productId: product.id, locationId: location.id, onHand: 0 });
    if (shelf.onHand + data.delta < shelf.reserved) {
      throw ApiError.conflict(`only ${shelf.available()} of ${product.sku} on ${location.code} are not held for orders`);
    }
    shelf.adjust(data.delta);
    const saved = found ? await this.stock.save(shelf) : await this.stock.insert(shelf);
    saved.product = product;
    saved.location = location;
    this.log.info(`stock of ${product.sku} on ${location.code} changed by ${data.delta}: ${data.reason}`);
    return toResponse(saved);
  }
}

function toResponse(s) {
  return {
    id: s.id, productId: s.product.id, sku: s.product.sku, locationId: s.location.id, locationCode: s.location.code,
    onHand: s.onHand, reserved: s.reserved, available: s.available(),
  };
}

module.exports = { StockService };
