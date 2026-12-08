const { Location, OrderLine, Product, Reservation, ReservationStatus, Stock } = require('../models');
const { byId, columns, unique } = require('./rows');

function compare(a, b) {
  return a < b ? -1 : a > b ? 1 : 0;
}

class ReservationRepository {
  constructor(store) {
    this.table = store.reservations;
    this.stock = store.stock;
    this.locations = store.locations;
    this.lines = store.orderLines;
    this.products = store.products;
  }

  /**
   * The reservations of some orders that have this status, with their shelves (and locations) and their lines (and
   * products), in pick order: by order, then location code, then line. Reservations on one shelf share its Stock.
   */
  async forOrders(orderIds, status) {
    const wanted = new Set(orderIds);
    const lines = byId(this.lines.where((l) => wanted.has(l.orderId)));
    const rows = this.table.where((r) => lines.has(r.orderLineId) && r.status === status);
    if (!rows.length) return [];
    const stockRows = byId(this.stock.getMany(unique(rows.map((r) => r.stockId))));
    const locations = byId(this.locations.getMany(unique([...stockRows.values()].map((s) => s.locationId))));
    const products = byId(this.products.getMany(unique(rows.map((r) => lines.get(r.orderLineId).productId))));
    const shelves = new Map([...stockRows].map(([id, s]) => [id,
      new Stock({ ...s, location: new Location(locations.get(s.locationId)) })]));
    return rows
      .map((r) => {
        const line = lines.get(r.orderLineId);
        return new Reservation({ ...r, stock: shelves.get(r.stockId),
          orderLine: new OrderLine({ ...line, product: new Product(products.get(line.productId)) }) });
      })
      .sort((a, b) => a.orderLine.orderId - b.orderLine.orderId ||
        compare(a.stock.location.code, b.stock.location.code) || a.orderLine.id - b.orderLine.id);
  }

  async activeForOrders(orderIds) {
    return this.forOrders(orderIds, ReservationStatus.ACTIVE);
  }

  async insert(reservation) {
    return new Reservation(this.table.insert(columns(reservation, ['stock', 'orderLine'])));
  }

  async save(reservation) {
    this.table.update(columns(reservation, ['stock', 'orderLine']));
    return reservation;
  }
}

module.exports = { ReservationRepository };
