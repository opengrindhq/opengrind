'use strict';
// Shipments: what each one took from the shelf, so that returns can be checked against it.

class Shipment {
    constructor(number, day) {
        this.number = number;
        this.day = day;
        this.pieces = new Map();   // item -> pieces its lines took, in the order taken
        this.returned = new Map(); // item -> units returned so far
    }

    /** Adds what one line took. */
    add(item, pieces) {
        if (!this.pieces.has(item)) this.pieces.set(item, []);
        this.pieces.get(item).push(...pieces);
        if (!this.returned.has(item)) this.returned.set(item, 0);
    }

    shipped(item) {
        let units = 0;
        for (const piece of this.pieces.get(item) || []) units += piece.units;
        return units;
    }

    /** Whether quantity units of item can still come back from this shipment. */
    canReturn(item, quantity) {
        if (!this.pieces.has(item) || quantity < 1) return false;
        return quantity <= this.shipped(item) - this.returned.get(item);
    }

    cost() {
        let total = 0;
        for (const taken of this.pieces.values()) {
            for (const piece of taken) total += piece.cost();
        }
        return total;
    }
}

module.exports = { Shipment };
