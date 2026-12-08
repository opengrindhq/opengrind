'use strict';
// The warehouse's stock ledger: the calls the warehouse screens make.
const days = require('./days.js');
const money = require('./money.js');
const { CostHistory } = require('./history.js');
const { Lot, Stock } = require('./lots.js');
const { Shipment } = require('./shipments.js');

/** One recorded move, with what undoing it needs. */
class Move {
    constructor(kind, day, item = null, undo = {}) {
        this.kind = kind; // 'receipt', 'shipment', 'return' or 'count'
        this.day = day;
        this.item = item;
        this.undo = undo;
    }
}

class InventoryLedger {
    constructor() {
        this._stock = new Map();     // item -> Stock
        this._history = new Map();   // item -> CostHistory
        this._shipments = [];        // shipment number n is _shipments[n - 1]
        this._moves = [];            // moves still standing, oldest first
    }

    /** Records a receipt of quantity units of item at unitCost dollars each. False if nothing was recorded. */
    receive(day, item, quantity, unitCost) {
        if (quantity < 1 || !this._inOrder(day)) return false;
        let mills;
        try {
            mills = money.parseCost(unitCost);
        } catch (e) {
            if (e instanceof money.CostError) return false;
            throw e;
        }
        const stock = this._stockOf(item);
        this._moves.push(new Move('receipt', day, item, { receiptMills: stock.receiptMills }));
        stock.receive(day, quantity, mills);
        return true;
    }

    /**
     * Ships quantities[i] units of items[i], oldest stock first, all or nothing. Returns the shipment's cost in
     * cents, or -1 if nothing was shipped.
     */
    ship(day, items, quantities) {
        if (items.length === 0 || items.length !== quantities.length || !this._inOrder(day)) return -1;
        if (quantities.some((quantity) => quantity < 1)) return -1;
        const shipment = new Shipment(this._shipments.length + 1, day);
        for (let i = 0; i < items.length; i++) {
            if (this.onHand(items[i]) < quantities[i]) {
                for (const line of shipment.lines) {
                    for (const piece of line.pieces) {
                        this._stock.get(line.item).add(new Lot(day, piece.units, piece.lot.unitMills, 'return'));
                    }
                    this._history.get(line.item).dropLast();
                }
                return -1;
            }
            const stock = this._stockOf(items[i]);
            const firstBefore = stock.first;
            const pieces = stock.take(quantities[i]);
            shipment.add(items[i], pieces, firstBefore);
            this._historyOf(items[i]).record(day, pieces.reduce((sum, piece) => sum + piece.cost(), 0));
        }
        this._shipments.push(shipment);
        this._moves.push(new Move('shipment', day));
        return shipment.cost();
    }

    /**
     * A customer sends back quantity units of item from a shipment, by its number. Returns what the units cost, in
     * cents, or -1 if the return was refused.
     */
    returnUnits(day, shipment, item, quantity) {
        if (!(shipment >= 1 && shipment <= this._shipments.length) || !this._inOrder(day)) return -1;
        const found = this._shipments[shipment - 1];
        if (!found.canReturn(item, quantity)) return -1;
        const stock = this._stockOf(item);
        let cost = 0;
        const back = found.comingBack(item, quantity);
        for (const piece of back) {
            stock.add(new Lot(day, piece.units, piece.lot.unitMills, 'return'));
            cost += piece.cost();
        }
        found.returned.set(item, found.returned.get(item) + quantity);
        this._historyOf(item).record(day, -cost);
        this._moves.push(new Move('return', day, item, { shipment: found, quantity, lots: back.length }));
        return cost;
    }

    /**
     * A stock count found `counted` units of item on the shelf; the ledger is corrected to match. Missing units are
     * written off, oldest first; extra units join the shelf at the latest receipt's cost. False if nothing was
     * recorded.
     */
    count(day, item, counted) {
        if (counted < 0 || !this._inOrder(day)) return false;
        const stock = this._stockOf(item);
        const move = new Move('count', day, item);
        if (counted < stock.onHand) {
            move.undo = { first: stock.first, pieces: stock.take(stock.onHand - counted) };
        } else if (counted > stock.onHand) {
            stock.add(new Lot(day, counted - stock.onHand, stock.receiptMills, 'count'));
            move.undo = { added: true };
        }
        this._moves.push(move);
        return true;
    }

    /** Takes back the latest move still standing and returns its kind, or "" when there is none. */
    undo() {
        if (this._moves.length === 0) return '';
        const move = this._moves.pop();
        if (move.kind === 'receipt') {
            const stock = this._stock.get(move.item);
            stock.dropLast();
            stock.receiptMills = move.undo.receiptMills;
        } else if (move.kind === 'shipment') {
            const shipment = this._shipments.pop();
            for (let i = shipment.lines.length - 1; i >= 0; i--) {
                const { item, pieces, firstBefore } = shipment.lines[i];
                this._stock.get(item).putBack(pieces, firstBefore);
                this._history.get(item).dropLast();
            }
        } else if (move.kind === 'return') {
            const stock = this._stock.get(move.item);
            for (let i = 0; i < move.undo.lots; i++) stock.dropLast();
            const { shipment, quantity } = move.undo;
            shipment.returned.set(move.item, shipment.returned.get(move.item) - quantity);
            this._history.get(move.item).dropLast();
        } else if (move.undo.pieces) {
            this._stock.get(move.item).putBack(move.undo.pieces, move.undo.first);
        } else if (move.undo.added) {
            this._stock.get(move.item).dropLast();
        }
        return move.kind;
    }

    onHand(item) {
        const stock = this._stock.get(item);
        return stock === undefined ? 0 : stock.onHand;
    }

    /** What the item's units on the shelf are worth, in cents. */
    value(item) {
        const stock = this._stock.get(item);
        return stock === undefined ? 0 : stock.value();
    }

    /** The cost of the item's units shipped from day start to day end, less the cost of its units returned then. */
    costOfGoods(item, start, end) {
        const history = this._history.get(item);
        if (history === undefined || !days.isDay(start) || !days.isDay(end)) return 0;
        return history.between(start, end);
    }

    /** A move can be recorded if the day is real and no earlier than the latest move still standing. */
    _inOrder(day) {
        return days.isDay(day) && (this._moves.length === 0 || day >= this._moves[this._moves.length - 1].day);
    }

    _stockOf(item) {
        if (!this._stock.has(item)) this._stock.set(item, new Stock(item));
        return this._stock.get(item);
    }

    _historyOf(item) {
        if (!this._history.has(item)) this._history.set(item, new CostHistory());
        return this._history.get(item);
    }
}

module.exports = { InventoryLedger };
