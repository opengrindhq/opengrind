/** A shelf in the warehouse, such as `A-01`. Pickers walk the shelves in code order, so stock is reserved and picked
 * in that order too. */
class Location {
  constructor({ id = null, code, description }) {
    Object.assign(this, { id, code, description });
  }
}

/**
 * How many of one product sit on one shelf. `onHand` is what is physically there; `reserved` is the part of it held
 * for orders that haven't been picked yet. What can still be sold is the difference. `product` and `location` are
 * read with it and aren't saved.
 */
class Stock {
  constructor({ id = null, productId, locationId, onHand = 0, reserved = 0, product = null, location = null }) {
    Object.assign(this, { id, productId, locationId, onHand, reserved, product, location });
  }

  available() {
    return this.onHand - this.reserved;
  }

  reserve(quantity) {
    this.reserved += quantity;
  }

  release(quantity) {
    this.reserved = Math.max(0, this.reserved - quantity);
  }

  /** The goods leave the shelf: they were reserved, and now they are gone. */
  pick(quantity) {
    this.onHand -= quantity;
    this.reserved -= quantity;
  }

  adjust(delta) {
    this.onHand += delta;
  }
}

module.exports = { Location, Stock };
