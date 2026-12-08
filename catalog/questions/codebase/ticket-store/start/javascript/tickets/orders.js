'use strict';
// Every order, and cancelling one.

/** What a checkout bought and what was paid for it. */
class Order {
    constructor(number, buyer, seats, paid) {
        this.number = number;
        this.buyer = buyer;
        this.seats = seats; // as they were in the cart
        this.paid = paid; // in cents
        this.cancelled = false;
    }
}

class Orders {
    constructor(codes) {
        this._codes = codes;
        this._placed = []; // order n is _placed[n - 1]
        this._byBuyer = new Map(); // oldest first
    }

    /**
     * Buys every seat in the cart, or none of them. Returns the new order, or null when the cart is empty or one of
     * its seats has been sold since it was added.
     */
    place(cart, code) {
        if (cart.isEmpty()) return null;
        for (const { event, seat } of cart.lines) {
            if (!event.isFree(seat)) return null;
        }
        const subtotal = cart.total(this._codes, code);
        const paid = this._codes.apply(code, subtotal);
        const order = new Order(this._placed.length + 1, cart.buyer, [...cart.lines], paid);
        for (const { event, seat } of order.seats) event.sell(seat, order.number);
        this._placed.push(order);
        if (!this._byBuyer.has(order.buyer)) this._byBuyer.set(order.buyer, []);
        this._byBuyer.get(order.buyer).push(order);
        return order;
    }

    get(number) {
        return number >= 1 && number <= this._placed.length ? this._placed[number - 1] : null;
    }

    ofBuyer(buyer) {
        return this._byBuyer.get(buyer) ?? [];
    }

    /** Cancels an order and puts its seats back on sale. Returns the order, or null if there is nothing to cancel. */
    cancel(number) {
        const order = this.get(number);
        if (order === null || order.cancelled) return null;
        for (const { event, seat } of order.seats) event.release(seat);
        order.cancelled = true;
        return order;
    }
}

module.exports = { Order, Orders };
