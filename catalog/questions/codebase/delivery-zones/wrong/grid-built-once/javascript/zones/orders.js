'use strict';
// Orders, and the zone each one was delivered from.
//
// An order belongs to the zone that covered its address when it was placed. Zones added later don't
// take orders from the past: the kitchen that cooked them has already been paid.

class OrderBook {
    constructor() {
        this.zoneOf = new Map(); // order id -> zone id, or '' when no zone covered it
        this.counts = new Map(); // zone id -> how many orders it has had
        this.turnedAway = 0;
    }

    record(order, zoneId) {
        if (this.zoneOf.has(order)) throw new Error(`order ${order} was already placed`);
        this.zoneOf.set(order, zoneId);
        if (zoneId) {
            this.counts.set(zoneId, this.count(zoneId) + 1);
        } else {
            this.turnedAway++;
        }
    }

    count(zoneId) {
        return this.counts.get(zoneId) ?? 0;
    }

    /** The k zones with the most orders, most first, ties by id. */
    busiest(k) {
        const byId = (a, b) => (a < b ? -1 : a > b ? 1 : 0);
        return [...this.counts]
            .sort((a, b) => b[1] - a[1] || byId(a[0], b[0]))
            .slice(0, k)
            .map(([zoneId]) => zoneId);
    }

    get size() {
        return this.zoneOf.size;
    }
}

module.exports = { OrderBook };
