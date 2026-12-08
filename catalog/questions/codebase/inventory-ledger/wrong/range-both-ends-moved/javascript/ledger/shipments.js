'use strict';
// Shipments: what each one took from the shelf, so that returns can be checked against it.
const { Piece } = require('./lots.js');

class Shipment {
    constructor(number, day) {
        this.number = number;
        this.day = day;
        this.pieces = new Map();   // item -> pieces its lines took, in the order taken
        this.returned = new Map(); // item -> units returned so far
        this.lines = [];           // { item, pieces, firstBefore } per line, for undo
    }

    /** Adds what one line took; firstBefore is the item's first open lot before the line. */
    add(item, pieces, firstBefore) {
        if (!this.pieces.has(item)) this.pieces.set(item, []);
        this.pieces.get(item).push(...pieces);
        if (!this.returned.has(item)) this.returned.set(item, 0);
        this.lines.push({ item, pieces, firstBefore });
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

    /** What a return of quantity units brings back, one piece per lot. Units taken last come back first. */
    comingBack(item, quantity) {
        let skip = this.returned.get(item);
        const taken = this.pieces.get(item);
        const out = [];
        for (let i = taken.length - 1; i >= 0 && quantity > 0; i--) {
            const piece = taken[i];
            if (skip >= piece.units) {
                skip -= piece.units;
                continue;
            }
            const units = Math.min(piece.units - skip, quantity);
            skip = 0;
            const last = out[out.length - 1];
            if (last && last.lot === piece.lot) out[out.length - 1] = new Piece(piece.lot, last.units + units);
            else out.push(new Piece(piece.lot, units));
            quantity -= units;
        }
        return out;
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
