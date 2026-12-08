'use strict';
// Seat holds: a buyer keeps seats for ten minutes while they decide, on the shop's own clock.

const HOLD_SECONDS = 600;
const MOST_SEATS_HELD = 6;

class Holds {
    constructor() {
        this._now = 0;
        this._holds = []; // { buyer, event, seats: Set, ends }
    }

    holder(event, seat) {
        for (const hold of this._holds) {
            if (hold.event === event && hold.seats.has(seat)) return hold.buyer;
        }
        return null;
    }

    heldIn(event) {
        let n = 0;
        for (const hold of this._holds) if (hold.event === event) n += hold.seats.size;
        return n;
    }

    heldBy(buyer, event) {
        let n = 0;
        for (const hold of this._holds) if (hold.buyer === buyer && hold.event === event) n += hold.seats.size;
        return n;
    }

    hold(buyer, event, seats) {
        this._holds.push({ buyer, event, seats: new Set(seats), ends: this._now + HOLD_SECONDS });
    }

    release(event, seat) {
        for (const hold of this._holds) if (hold.event === event) hold.seats.delete(seat);
        this._holds = this._holds.filter((hold) => hold.seats.size > 0);
    }

    advance(seconds) {
        this._now += seconds;
        this._holds = this._holds.filter((hold) => hold.ends > this._now);
    }
}

module.exports = { Holds, HOLD_SECONDS, MOST_SEATS_HELD };
