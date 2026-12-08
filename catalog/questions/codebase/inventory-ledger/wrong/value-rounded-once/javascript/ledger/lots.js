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
        this.first = 0;         // every lot before this is used up, every lot from it on has units left
        this.onHand = 0;
        this.worth = 0;         // what the shelf is worth in cents, kept up to date by every change
        this.receiptMills = 0;  // unit cost of the latest receipt, for counts that find extra units
    }

    receive(day, quantity, unitMills) {
        this.add(new Lot(day, quantity, unitMills, 'receipt'));
        this.receiptMills = unitMills;
    }

    add(lot) {
        this.lots.push(lot);
        this.onHand += lot.left;
        this.worth += money.pieceCost(lot.left, lot.unitMills);
    }

    /** Removes the newest lot, when the move that added it is undone. Nothing has been taken from it. */
    dropLast() {
        const lot = this.lots.pop();
        this.onHand -= lot.left;
        this.worth -= money.pieceCost(lot.left, lot.unitMills);
    }

    /** Takes from the oldest lots first and returns the pieces. The caller has checked there are enough units. */
    take(quantity) {
        const pieces = [];
        while (quantity > 0) {
            const lot = this.lots[this.first];
            const units = Math.min(quantity, lot.left);
            this._setLeft(lot, lot.left - units);
            quantity -= units;
            pieces.push(new Piece(lot, units));
            if (lot.left === 0) this.first++;
        }
        return pieces;
    }

    /** Returns taken pieces to the lots they came from; firstBefore is where `first` stood before that take. */
    putBack(pieces, firstBefore) {
        for (let i = pieces.length - 1; i >= 0; i--) this._setLeft(pieces[i].lot, pieces[i].lot.left + pieces[i].units);
        this.first = firstBefore;
    }

    /** What the shelf is worth, in cents. */
    value() {
        let mills = 0;
        for (let i = this.first; i < this.lots.length; i++) mills += this.lots[i].left * this.lots[i].unitMills;
        return money.cents(mills);
    }

    _setLeft(lot, left) {
        this.onHand += left - lot.left;
        this.worth += money.pieceCost(left, lot.unitMills) - money.pieceCost(lot.left, lot.unitMills);
        lot.left = left;
    }
}

module.exports = { Lot, Piece, Stock };
