'use strict';
// The warehouse's stock ledger: the calls the warehouse screens make.
const days = require('./days.js');
const money = require('./money.js');
const { CostHistory } = require('./history.js');
const { Lot, Stock } = require('./lots.js');
const { Shipment } = require('./shipments.js');

class InventoryLedger {
    constructor() {
        this._stock = new Map();     // item -> Stock
        this._history = new Map();   // item -> CostHistory
        this._shipments = [];        // shipment number n is _shipments[n - 1]
        this._lastDay = '';          // day of the latest move; YYYY-MM-DD sorts as text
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
        this._stockOf(item).receive(day, quantity, mills);
        this._lastDay = day;
        return true;
    }

    /**
     * Ships quantities[i] units of items[i], oldest stock first, all or nothing. Returns the shipment's cost in
     * cents, or -1 if nothing was shipped.
     */
    ship(day, items, quantities) {
        if (items.length === 0 || items.length !== quantities.length || !this._inOrder(day)) return -1;
        for (let i = 0; i < items.length; i++) {
            if (quantities[i] < 1 || this.onHand(items[i]) < quantities[i]) return -1;
        }
        const shipment = new Shipment(this._shipments.length + 1, day);
        for (let i = 0; i < items.length; i++) {
            const pieces = this._stockOf(items[i]).take(quantities[i]);
            shipment.add(items[i], pieces);
            this._historyOf(items[i]).record(day, pieces.reduce((sum, piece) => sum + piece.cost(), 0));
        }
        this._shipments.push(shipment);
        this._lastDay = day;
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
        const lot = new Lot(day, quantity, stock.receiptMills, 'return');
        stock.add(lot);
        found.returned.set(item, found.returned.get(item) + quantity);
        const cost = money.pieceCost(quantity, lot.unitMills);
        this._historyOf(item).record(day, -cost);
        this._lastDay = day;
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
        if (counted < stock.onHand) {
            stock.take(stock.onHand - counted);
        } else if (counted > stock.onHand) {
            stock.add(new Lot(day, counted - stock.onHand, stock.receiptMills, 'count'));
        }
        this._lastDay = day;
        return true;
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

    /** A move can be recorded if the day is real and no earlier than the latest move. */
    _inOrder(day) {
        return days.isDay(day) && day >= this._lastDay;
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
