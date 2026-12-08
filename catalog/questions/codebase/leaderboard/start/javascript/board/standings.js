'use strict';
// The board in order: who is first, who is second, and so on.
//
// Sorting the whole board is the expensive part, so it is done only when a query needs the order and
// something has changed since the last sort.

class Standings {
    constructor() {
        this._entries = new Map(); // player id -> Entry
        this._order = [];          // every entry, best first, as of the last sort
        this._place = new Map();   // player id -> index in _order
        this._sorted = true;
    }

    get size() {
        return this._entries.size;
    }

    has(name) {
        return this._entries.has(name);
    }

    get(name) {
        return this._entries.get(name);
    }

    /** Puts a new player on the board. */
    add(entry) {
        this._entries.set(entry.name, entry);
        this.changed();
    }

    /** Marks the order out of date, so the next query sorts again. */
    changed() {
        this._sorted = false;
    }

    /** Every entry, best first. */
    ordered() {
        if (!this._sorted) {
            this._order = [...this._entries.values()].sort((a, b) => (b.score - a.score) || (b.reached - a.reached));
            this._place = new Map(this._order.map((entry, i) => [entry.name, i]));
            this._sorted = true;
        }
        return this._order;
    }

    /** Where the player is in ordered(), counting from 0, or -1 when they aren't on the board. */
    indexOf(name) {
        this.ordered();
        const index = this._place.get(name);
        return index === undefined ? -1 : index;
    }
}

module.exports = { Standings };
