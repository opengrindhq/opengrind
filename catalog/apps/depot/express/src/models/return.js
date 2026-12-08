/**
 * REQUESTED until the parcel reaches the warehouse; a manager then receives it, which restocks what can be sold
 * again and refunds it (REFUNDED), or rejects it (REJECTED).
 */
const ReturnStatus = Object.freeze({
  REQUESTED: 'REQUESTED',
  REFUNDED: 'REFUNDED',
  REJECTED: 'REJECTED',
});

/** Some units of one order line coming back. `resellable` is set when the parcel is received. `orderLine` (with its
 * product) is read with it and isn't saved. */
class ReturnLine {
  constructor({ id = null, returnId = null, orderLineId, quantity, resellable = null, orderLine = null }) {
    Object.assign(this, { id, returnId, orderLineId, quantity, resellable, orderLine });
  }

  inspected(resellable) {
    this.resellable = resellable;
  }
}

/** A customer sending goods back. `order` and `lines` are read with it and saved apart from it. */
class ReturnRequest {
  constructor({ id = null, orderId, status = ReturnStatus.REQUESTED, reason, requestedAt, closedAt = null,
    note = null, refundCents = null, order = null, lines = [] }) {
    Object.assign(this, { id, orderId, status, reason, requestedAt, closedAt, note, refundCents, order, lines });
  }

  addLine(orderLine, quantity) {
    const line = new ReturnLine({ returnId: this.id, orderLineId: orderLine.id, quantity, orderLine });
    this.lines.push(line);
    return line;
  }

  refunded(at, amountCents) {
    this.status = ReturnStatus.REFUNDED;
    this.closedAt = at;
    this.refundCents = amountCents;
  }

  reject(at, note) {
    this.status = ReturnStatus.REJECTED;
    this.closedAt = at;
    this.note = note;
  }
}

/** Money paid back: for a received return (`returnId`), or in full for a paid order that was cancelled. */
class Refund {
  constructor({ id = null, orderId, returnId = null, amountCents, createdAt }) {
    Object.assign(this, { id, orderId, returnId, amountCents, createdAt });
  }
}

module.exports = { ReturnStatus, ReturnLine, ReturnRequest, Refund };
