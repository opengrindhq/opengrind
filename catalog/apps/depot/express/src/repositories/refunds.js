const { Refund } = require('../models');
const { sum } = require('./rows');

class RefundRepository {
  constructor(store) {
    this.table = store.refunds;
  }

  async insert(refund) {
    return new Refund(this.table.insert({ ...refund }));
  }

  /** Every refund made in [from, to), whichever orders it was for, added up. */
  async totalBetween(from, to) {
    return sum(this.table.where((r) => r.createdAt >= from && r.createdAt < to), (r) => r.amountCents);
  }
}

module.exports = { RefundRepository };
