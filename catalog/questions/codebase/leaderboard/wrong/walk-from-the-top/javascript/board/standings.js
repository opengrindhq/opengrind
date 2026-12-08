'use strict';
// The board in order, kept sorted as scores arrive.

function before(a, b) {
    return a.score !== b.score ? a.score > b.score : a.reached < b.reached;
}

class Standings {
    constructor() {
        this._entries = new Map(); // player id -> Entry
        this._order = [];          // every entry, best first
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
        this._insert(entry);
    }

    remove(entry) {
        this._entries.delete(entry.name);
        this._order.splice(this._order.indexOf(entry), 1);
    }

    raiseScore(entry, score, reached) {
        this._order.splice(this._order.indexOf(entry), 1);
        entry.score = score;
        entry.reached = reached;
        this._insert(entry);
    }

    ordered() {
        return this._order;
    }

    /** Looks for the player from the top of the order. */
    indexOf(name) {
        const entry = this._entries.get(name);
        if (entry === undefined) return -1;
        return this._order.indexOf(entry);
    }

    _insert(entry) {
        let lo = 0;
        let hi = this._order.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (before(this._order[mid], entry)) lo = mid + 1;
            else hi = mid;
        }
        this._order.splice(lo, 0, entry);
    }
}

module.exports = { Standings };
