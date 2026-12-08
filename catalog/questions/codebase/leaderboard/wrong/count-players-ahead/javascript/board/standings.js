'use strict';
// The board: every player's entry, and the order worked out when it is asked for.

function before(a, b) {
    return a.score !== b.score ? a.score > b.score : a.reached < b.reached;
}

class Standings {
    constructor() {
        this._entries = new Map(); // player id -> Entry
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
    }

    remove(entry) {
        this._entries.delete(entry.name);
    }

    raiseScore(entry, score, reached) {
        entry.score = score;
        entry.reached = reached;
    }

    ordered() {
        return [...this._entries.values()].sort((a, b) => (b.score - a.score) || (a.reached - b.reached));
    }

    /** The number of players ahead of this one, or -1 when they aren't on the board. */
    indexOf(name) {
        const entry = this._entries.get(name);
        if (entry === undefined) return -1;
        let ahead = 0;
        for (const other of this._entries.values()) if (before(other, entry)) ahead += 1;
        return ahead;
    }
}

module.exports = { Standings };
