'use strict';
// The shop's backend: the calls its pages make.
const dates = require('./dates.js');
const paging = require('./paging.js');
const { Cart } = require('./carts.js');
const { Event, EventCatalog } = require('./events.js');
const { Holds, MOST_SEATS_HELD } = require('./holds.js');
const { Orders } = require('./orders.js');
const { DiscountCodes } = require('./pricing.js');

class TicketStore {
    constructor() {
        this._events = new EventCatalog();
        this._codes = new DiscountCodes();
        this._orders = new Orders(this._codes);
        this._carts = new Map(); // buyer -> Cart
        this._holds = new Holds();
    }

    /** Adds an event with seats numbered from 1, each at price cents. A time that can't be read adds nothing. */
    addEvent(event, when, seats, price) {
        let starts;
        try {
            starts = dates.parseTime(when);
        } catch (e) {
            if (e instanceof dates.DateError) return;
            throw e;
        }
        if (seats < 1 || price < 0) return;
        this._events.add(new Event(event, when.trim(), starts, seats, price));
    }

    /** The ids of the events on one page of a search from day start to day end. */
    search(start, end, page, size) {
        let found;
        try {
            found = this._events.between(start, end);
        } catch (e) {
            if (e instanceof dates.DateError) return [];
            throw e;
        }
        return paging.pageOf(found, page, size).map((event) => event.id);
    }

    addCode(code, percent) {
        this._codes.add(code, percent);
    }

    /**
     * Puts one seat in the buyer's cart. False if there is no such seat, it is sold or held by someone else, it is in
     * the cart already, or the cart is full.
     */
    addToCart(buyer, event, seat) {
        const found = this._events.get(event);
        if (found === undefined || !found.hasSeat(seat) || !found.isFree(seat)) return false;
        if (this._heldByAnother(buyer, found, seat)) return false;
        const cart = this._cart(buyer);
        if (cart.has(found, seat) || cart.isFull()) return false;
        cart.add(found, seat);
        return true;
    }

    /** Takes one seat out of the buyer's cart. False if it wasn't there. */
    removeFromCart(buyer, event, seat) {
        const found = this._events.get(event);
        if (found === undefined) return false;
        return this._cart(buyer).remove(found, seat);
    }

    /**
     * Buys the buyer's cart with a discount code, or "" for none. Returns the cents paid, or -1 if nothing was
     * bought. The cart is empty afterwards either way.
     */
    checkout(buyer, code) {
        const cart = this._cart(buyer);
        const blocked = cart.lines.some(({ event, seat }) => this._heldByAnother(buyer, event, seat));
        const order = blocked ? null : this._orders.place(cart, code);
        cart.clear();
        if (order === null) return -1;
        for (const { event, seat } of order.seats) this._holds.release(event.id, seat);
        return order.paid;
    }

    /** Cancels an order by its number. Returns the cents paid back, or -1 for no such order or one already cancelled. */
    cancel(order) {
        const cancelled = this._orders.cancel(order);
        return cancelled === null ? -1 : cancelled.paid;
    }

    /** The numbers of the buyer's orders that haven't been cancelled, oldest first. */
    orders(buyer) {
        return this._orders.ofBuyer(buyer).filter((order) => !order.cancelled).map((order) => order.number);
    }

    /** How many of the event's seats are still for sale; 0 for an event we don't have. */
    seatsLeft(event) {
        const found = this._events.get(event);
        if (found === undefined) return 0;
        let left = 0;
        for (const seat of found.seats.values()) {
            if (seat.isFree() && this._holds.holder(found.id, seat.number) === null) left += 1;
        }
        return left;
    }

    /** Holds every one of the seats for the buyer for ten minutes, or none of them. */
    hold(buyer, event, seats) {
        const found = this._events.get(event);
        if (found === undefined || seats.length === 0 || new Set(seats).size !== seats.length) return false;
        if (this._holds.heldBy(buyer, found.id) + seats.length > MOST_SEATS_HELD) return false;
        for (const seat of seats) {
            if (!found.hasSeat(seat) || !found.isFree(seat) || this._holds.holder(found.id, seat) !== null) return false;
        }
        this._holds.hold(buyer, found.id, seats);
        return true;
    }

    /** Moves the shop's clock on by some seconds. */
    advance(seconds) {
        if (seconds > 0) this._holds.advance(seconds);
    }

    _heldByAnother(buyer, event, seat) {
        const holder = this._holds.holder(event.id, seat);
        return holder !== null && holder !== buyer;
    }

    _cart(buyer) {
        if (!this._carts.has(buyer)) this._carts.set(buyer, new Cart(buyer));
        return this._carts.get(buyer);
    }
}

module.exports = { TicketStore };
