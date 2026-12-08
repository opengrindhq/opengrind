'use strict';
// DeliveryZones: which zone delivers to an address, and how many orders each zone has had.
//
//     const zones = new DeliveryZones();
//     zones.addZone('old-town', [[0, 0], [800, 0], [800, 600], [0, 600]]);
//     zones.zoneAt(400, 300);             // 'old-town'
//     zones.placeOrder('o1', 400, 300);   // 'old-town'
//     zones.ordersIn('old-town');         // 1
const { readZones } = require('./mapfile.js');
const { OrderBook } = require('./orders.js');
const { ZoneRegistry } = require('./registry.js');

class DeliveryZones {
    constructor() {
        this.registry = new ZoneRegistry();
        this.orders = new OrderBook();
    }

    /** Takes a new zone: its id, and its corners in order around it as [x, y] pairs. */
    addZone(zone, corners) {
        this.registry.add(zone, corners);
    }

    /** The id of the zone that delivers to (x, y), or '' when none does. */
    zoneAt(x, y) {
        const found = this.registry.find(x, y);
        return found ? found.id : '';
    }

    /** Records an order for the address (x, y) and returns the zone it went to, or ''. */
    placeOrder(order, x, y) {
        const zone = this.zoneAt(x, y);
        this.orders.record(order, zone);
        return zone;
    }

    /** How many orders the zone has had. */
    ordersIn(zone) {
        return this.orders.count(zone);
    }

    /** Adds every zone in a file from the map tool, and returns how many there were. */
    loadMap(text) {
        const zones = readZones(text);
        for (const { zone, corners } of zones) this.registry.add(zone, corners);
        return zones.length;
    }

    /** The zones whose box overlaps this zone's, by id. */
    neighbours(zone) {
        return this.registry.near(zone).sort();
    }

    /** One line about a zone, for the operations team's terminal. */
    describe(zone) {
        const found = this.registry.get(zone);
        if (found === null) return `${zone}: no such zone`;
        const { box } = found;
        return `${found.id}: ${found.corners.length} corners, ${Math.abs(found.areaKm2).toFixed(2)} km2, `
            + `${box.width} x ${box.height} m, ${this.orders.count(zone)} orders`;
    }

    stats() {
        return {
            zones: this.registry.size,
            orders: this.orders.size,
            turnedAway: this.orders.turnedAway,
            busiest: this.orders.busiest(3),
        };
    }
}

module.exports = { DeliveryZones };
