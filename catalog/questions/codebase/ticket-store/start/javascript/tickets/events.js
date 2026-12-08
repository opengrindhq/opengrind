'use strict';
// Events, their seats, and the catalogue the search pages read.
const dates = require('./dates.js');

class Seat {
    constructor(number) {
        this.number = number;
        this.order = 0; // the order that bought it, or 0 while it is for sale
    }

    isFree() {
        return this.order === 0;
    }
}

class Event {
    constructor(id, when, starts, capacity, price) {
        this.id = id;
        this.when = when; // for the pages
        this.starts = starts; // in minutes, see dates.js
        this.capacity = capacity;
        this.price = price; // in cents, for each seat
        this.seats = new Map();
        for (let number = 1; number <= capacity; number++) this.seats.set(number, new Seat(number));
    }

    hasSeat(number) {
        return this.seats.has(number);
    }

    isFree(number) {
        return this.seats.get(number).isFree();
    }

    sell(number, orderNumber) {
        this.seats.get(number).order = orderNumber;
    }

    release(number) {
        this.seats.get(number).order = 0;
    }

    seatsLeft() {
        let left = 0;
        for (const seat of this.seats.values()) {
            if (seat.isFree()) left += 1;
        }
        return left;
    }
}

/** Every event, and the search the shop's pages make. */
class EventCatalog {
    constructor() {
        this._events = []; // in the order they were added
        this._byId = new Map();
    }

    /** Adds an event. An id already in the catalogue is left as it was. */
    add(event) {
        if (this._byId.has(event.id)) return false;
        this._events.push(event);
        this._byId.set(event.id, event);
        return true;
    }

    get(id) {
        return this._byId.get(id);
    }

    /** The events from firstDay to lastDay, both days included, earliest first. */
    between(firstDay, lastDay) {
        const start = dates.parseDay(firstDay);
        const end = dates.parseDay(lastDay);
        const found = this._events.filter((event) => start <= event.starts && event.starts <= end);
        return earliestFirst(found);
    }
}

/** Events in the order they happen. Events at the same time keep the order they came in. */
function earliestFirst(found) {
    return found.sort((a, b) => (a.when < b.when ? -1 : a.when > b.when ? 1 : 0));
}

module.exports = { Seat, Event, EventCatalog, earliestFirst };
