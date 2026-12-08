'use strict';
// The board in order: who is first, who is second, and so on.
//
// The order is kept as entries change, never sorted again. It lives in blocks: short sorted arrays,
// each wholly before the next. A change touches one block, and a place is the sizes of the blocks
// before it plus a binary search inside one. Nothing here costs more than the number of blocks.

const LOAD = 300; // a block splits in two when it passes twice this

/** True when a is before b: best score first; on equal scores, the one that reached it first. reached is unique. */
function before(a, b) {
    return a.score !== b.score ? a.score > b.score : a.reached < b.reached;
}

/** The first index in `items` whose entry is not before `entry`. */
function lowerBound(items, entry) {
    let lo = 0;
    let hi = items.length;
    while (lo < hi) {
        const mid = (lo + hi) >> 1;
        if (before(items[mid], entry)) lo = mid + 1;
        else hi = mid;
    }
    return lo;
}

class Standings {
    constructor() {
        this._entries = new Map(); // player id -> Entry
        this._blocks = [];         // sorted arrays of entries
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

    /** Puts a player on the board. */
    add(entry) {
        this._entries.set(entry.name, entry);
        this._insert(entry);
    }

    /** Takes a player off the board. */
    remove(entry) {
        this._entries.delete(entry.name);
        this._delete(entry);
    }

    /** Moves a player to a better score: out of the old place, then into the new one. */
    raiseScore(entry, score, reached) {
        this._delete(entry);
        entry.score = score;
        entry.reached = reached;
        this._insert(entry);
    }

    /** Where the player is in the order, counting from 0, or -1 when they aren't on the board. */
    indexOf(name) {
        const entry = this._entries.get(name);
        if (entry === undefined) return -1;
        const j = this._blockFor(entry);
        let before = 0;
        for (let i = 0; i < j; i++) before += this._blocks[i].length;
        return before + lowerBound(this._blocks[j], entry);
    }

    /** The order as a read-only view: slice(start, stop) reads only the blocks it covers. */
    ordered() {
        return this;
    }

    slice(start, stop) {
        const found = [];
        let skipped = 0;
        for (const block of this._blocks) {
            if (skipped + block.length > start) {
                for (let i = Math.max(0, start - skipped); i < Math.min(block.length, stop - skipped); i++) found.push(block[i]);
            }
            skipped += block.length;
            if (skipped >= stop) break;
        }
        return found;
    }

    *[Symbol.iterator]() {
        for (const block of this._blocks) yield* block;
    }

    /** The block that holds, or would hold, the entry: the first whose last entry is not before it. */
    _blockFor(entry) {
        let lo = 0;
        let hi = this._blocks.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            const block = this._blocks[mid];
            if (before(block[block.length - 1], entry)) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    _insert(entry) {
        if (this._blocks.length === 0) {
            this._blocks.push([entry]);
            return;
        }
        const j = Math.min(this._blockFor(entry), this._blocks.length - 1);
        const block = this._blocks[j];
        block.splice(lowerBound(block, entry), 0, entry);
        if (block.length > 2 * LOAD) this._blocks.splice(j, 1, block.slice(0, LOAD), block.slice(LOAD));
    }

    _delete(entry) {
        const j = this._blockFor(entry);
        const block = this._blocks[j];
        block.splice(lowerBound(block, entry), 1);
        if (block.length === 0) this._blocks.splice(j, 1);
    }
}

module.exports = { Standings };
