// Expires unpaid orders whose hold has run out and puts their stock back on sale. server.js runs it every release
// interval when the settings allow; an admin can also run it at once through the API. createApp() never starts the
// timer, so the tests have none.
const { OrderStatus } = require('../models');

class ReleaseJob {
  constructor({ orders, reservations, stockService, settings, clock, log }) {
    Object.assign(this, { orders, reservations, stockService, settings, clock, log });
    this.timer = null;
  }

  /** How many orders expired. */
  async releaseExpired() {
    const now = this.clock.now();
    const expired = (await this.orders.withStatus(OrderStatus.RESERVED))
      .filter((o) => o.reservedUntil !== null && o.reservedUntil <= now);
    for (const order of expired) {
      await this.stockService.release(await this.reservations.activeForOrders([order.id]));
      order.expire();
      await this.orders.save(order);
    }
    if (expired.length) this.log.info(`released the stock of ${expired.length} unpaid orders`);
    return expired.length;
  }

  /** Runs the job every release interval until stop(). It doesn't keep the process alive by itself. */
  start() {
    if (this.timer) return;
    const round = async () => {
      try {
        await this.releaseExpired();
      } catch (error) {
        this.log.error('the release job failed', error);
      }
    };
    this.timer = setInterval(round, this.settings.releaseIntervalMs);
    this.timer.unref();
    round();
  }

  stop() {
    clearInterval(this.timer);
    this.timer = null;
  }
}

module.exports = { ReleaseJob };
