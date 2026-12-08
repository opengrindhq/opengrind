'use strict';
// The board: every player's entry, and the order worked out again whenever something has changed.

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

    add(entry) {
        this._entries.set(entry.name, entry);
        this.changed();
    }

    remove(entry) {
        this._entries.delete(entry.name);
        this.changed();
    }

    raiseScore(entry, score, reached) {
        entry.score = score;
        entry.reached = reached;
        this.changed();
    }

    changed() {
        this._sorted = false;
    }

    ordered() {
        if (!this._sorted) {
            this._order = [...this._entries.values()].sort((a, b) => (b.score - a.score) || (a.reached - b.reached));
            this._place = new Map(this._order.map((entry, i) => [entry.name, i]));
            this._sorted = true;
        }
        return this._order;
    }

    indexOf(name) {
        this.ordered();
        const index = this._place.get(name);
        return index === undefined ? -1 : index;
    }
}

module.exports = { Standings };
