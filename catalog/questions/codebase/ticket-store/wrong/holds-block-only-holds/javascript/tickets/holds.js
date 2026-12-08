'use strict';
// Seat holds: a buyer keeps seats for ten minutes while they decide, on the shop's own clock.

const HOLD_SECONDS = 600;
const MOST_SEATS_HELD = 6; // by one buyer, in one event

/** A binary heap of endings: the soonest first, the older hold first on a tie. */
class EndingHeap {
    constructor() {
        this._items = [];
    }

    get size() {
        return this._items.length;
    }

    peek() {
        return this._items[0];
    }

    push(item) {
        const items = this._items;
        items.push(item);
        let i = items.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (!EndingHeap._before(items[i], items[parent])) break;
            [items[i], items[parent]] = [items[parent], items[i]];
            i = parent;
        }
    }

    pop() {
        const items = this._items;
        const top = items[0];
        const last = items.pop();
        if (items.length > 0) {
            items[0] = last;
            let i = 0;
            for (;;) {
                const left = 2 * i + 1;
                const right = left + 1;
                let best = i;
                if (left < items.length && EndingHeap._before(items[left], items[best])) best = left;
                if (right < items.length && EndingHeap._before(items[right], items[best])) best = right;
                if (best === i) break;
                [items[i], items[best]] = [items[best], items[i]];
                i = best;
            }
        }
        return top;
    }

    static _before(a, b) {
        return a.ends !== b.ends ? a.ends < b.ends : a.hold < b.hold;
    }
}

class Holds {
    constructor() {
        this._now = 0; // seconds on the shop's clock
        this._holder = new Map(); // event id -> (seat -> { buyer, hold })
        this._byBuyer = new Map(); // buyer and event id -> seats held
        this._inEvent = new Map(); // event id -> seats held
        this._ending = new EndingHeap();
        this._made = 0;
    }

    /** Who holds the seat now, or null. */
    holder(event, seat) {
        const held = this._holder.get(event)?.get(seat);
        return held === undefined ? null : held.buyer;
    }

    heldIn(event) {
        return this._inEvent.get(event) ?? 0;
    }

    heldBy(buyer, event) {
        return this._byBuyer.get(`${buyer}\n${event}`) ?? 0;
    }

    /** Holds the seats for the buyer from now. The caller has checked that none is sold or held. */
    hold(buyer, event, seats) {
        this._made += 1;
        if (!this._holder.has(event)) this._holder.set(event, new Map());
        const held = this._holder.get(event);
        for (const seat of seats) {
            held.set(seat, { buyer, hold: this._made });
            this._ending.push({ ends: this._now + HOLD_SECONDS, hold: this._made, event, seat });
        }
        this._count(buyer, event, seats.length);
    }

    /** Ends the hold on one seat, if it has one: it was bought, or its time is up. */
    release(event, seat) {
        const seats = this._holder.get(event);
        const held = seats?.get(seat);
        if (held === undefined) return;
        seats.delete(seat);
        this._count(held.buyer, event, -1);
    }

    /** Moves the clock on. A hold ends the moment its ten minutes are up. */
    advance(seconds) {
        this._now += seconds;
        while (this._ending.size > 0 && this._ending.peek().ends <= this._now) {
            const next = this._ending.pop();
            const held = this._holder.get(next.event)?.get(next.seat);
            if (held !== undefined && held.hold === next.hold) this.release(next.event, next.seat);
        }
    }

    _count(buyer, event, change) {
        const key = `${buyer}\n${event}`;
        this._byBuyer.set(key, (this._byBuyer.get(key) ?? 0) + change);
        this._inEvent.set(event, (this._inEvent.get(event) ?? 0) + change);
    }
}

module.exports = { Holds, HOLD_SECONDS, MOST_SEATS_HELD };
