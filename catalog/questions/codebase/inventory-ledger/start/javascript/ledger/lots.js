'use strict';
// The stock of one item: its lots in the order they joined the shelf, and taking from the oldest.
const money = require('./money.js');

/** Units that joined the shelf together at one unit cost: a receipt, a return, or extra units a count found. */
class Lot {
    constructor(day, quantity, unitMills, source) {
        this.day = day;
        this.quantity = quantity;
        this.left = quantity;
        this.unitMills = unitMills;
        this.source = source; // 'receipt', 'return' or 'count'
    }
}

/** Units that one line of a move took from one lot. */
class Piece {
    constructor(lot, units) {
        this.lot = lot;
        this.units = units;
    }

    cost() {
        return money.pieceCost(this.units, this.lot.unitMills);
    }
}

class Stock {
    constructor(item) {
        this.item = item;
        this.lots = [];         // oldest first; used-up lots stay, so the stock report can show where units went
        this.onHand = 0;
        this.receiptMills = 0;  // unit cost of the latest receipt, for counts that find extra units
    }

    receive(day, quantity, unitMills) {
        this.add(new Lot(day, quantity, unitMills, 'receipt'));
        this.receiptMills = unitMills;
    }

    add(lot) {
        this.lots.push(lot);
        this.onHand += lot.left;
    }

    /** Takes from the oldest lots first and returns the pieces. The caller has checked there are enough units. */
    take(quantity) {
        const pieces = [];
        let wanted = quantity;
        for (const lot of this.lots) {
            if (wanted === 0) break;
            if (lot.left === 0) continue;
            const units = Math.min(wanted, lot.left);
            lot.left -= units;
            wanted -= units;
            pieces.push(new Piece(lot, units));
        }
        this.onHand -= quantity;
        return pieces;
    }

    /** What the shelf is worth, in cents. */
    value() {
        let total = 0;
        for (const lot of this.lots) total += lot.left * money.cents(lot.unitMills);
        return total;
    }
}

module.exports = { Lot, Piece, Stock };
