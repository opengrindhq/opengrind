const { ApiError } = require('../errors');
const { addDays } = require('../util/dates');
const formats = require('../util/formats');

/** Figures for the managers. */
class ReportService {
  constructor({ orders, refunds, stock }) {
    Object.assign(this, { orders, refunds, stock });
  }

  /**
   * Orders paid between two days (both included) and what they came to, less what was refunded in those days,
   * whichever orders the refunds were for. `from` and `to` are the starts of UTC days.
   */
  async sales(from, to) {
    if (to < from) throw ApiError.badRequest('to: must not be before from');
    // Report days are UTC days: from the start of the first to the start of the day after the last.
    const end = addDays(to, 1);
    const sales = await this.orders.salesBetween(from, end);
    const refunded = await this.refunds.totalBetween(from, end);
    return {
      from: formats.day(from), to: formats.day(to), orders: sales.orders, revenueCents: sales.revenueCents,
      refundsCents: refunded, netCents: sales.revenueCents - refunded,
    };
  }

  /** Products with no more than `threshold` left to sell, by SKU. */
  async lowStock(threshold) {
    if (threshold < 0) throw ApiError.badRequest('threshold: must be greater than or equal to 0');
    return this.stock.lowStock(threshold);
  }
}

module.exports = { ReportService };
