'use strict';
// Each buyer's cart: the seats they mean to buy, until they check out.

const MOST_SEATS = 10; // in one cart, across every event

class Cart {
    constructor(buyer) {
        this.buyer = buyer;
        this.lines = []; // { event, seat }, in the order they were added
    }

    has(event, seat) {
        return this._indexOf(event, seat) >= 0;
    }

    isFull() {
        return this.lines.length >= MOST_SEATS;
    }

    add(event, seat) {
        this.lines.push({ event, seat });
    }

    /** Takes a seat out of the cart. False if it wasn't in it. */
    remove(event, seat) {
        const at = this._indexOf(event, seat);
        if (at < 0) return false;
        this.lines.splice(at, 1);
        return true;
    }

    isEmpty() {
        return this.lines.length === 0;
    }

    clear() {
        this.lines = [];
    }

    /** What the cart page shows the buyer: the seats' prices added up, after the code. */
    total(codes, code) {
        let total = 0;
        for (const line of this.lines) total += line.event.price;
        return codes.apply(code, total);
    }

    _indexOf(event, seat) {
        return this.lines.findIndex((line) => line.event === event && line.seat === seat);
    }
}

module.exports = { Cart, MOST_SEATS };
