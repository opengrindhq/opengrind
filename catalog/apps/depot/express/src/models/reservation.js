/** ACTIVE counts in the shelf's `reserved`; picking makes it FULFILLED, and a cancelled or expired order RELEASED. */
const ReservationStatus = Object.freeze({
  ACTIVE: 'ACTIVE',
  FULFILLED: 'FULFILLED',
  RELEASED: 'RELEASED',
});

/**
 * Part of an order line held on one shelf. A line that one shelf can't cover has a reservation on each shelf it
 * takes from. `stock` (with its location) and `orderLine` (with its product) are read with it and aren't saved.
 */
class Reservation {
  constructor({ id = null, orderLineId, stockId, quantity, status = ReservationStatus.ACTIVE, createdAt,
    stock = null, orderLine = null }) {
    Object.assign(this, { id, orderLineId, stockId, quantity, status, createdAt, stock, orderLine });
  }

  release() {
    if (this.status === ReservationStatus.ACTIVE) {
      this.stock.release(this.quantity);
      this.status = ReservationStatus.RELEASED;
    }
  }

  fulfil() {
    if (this.status === ReservationStatus.ACTIVE) {
      this.stock.pick(this.quantity);
      this.status = ReservationStatus.FULFILLED;
    }
  }
}

module.exports = { ReservationStatus, Reservation };
