'use strict';
// The latest searches, for the support console. Suggestions never read it.
//
// Support opens it when someone asks why a word is, or isn't, suggested.

const { Match, compare } = require('./ranking.js');

class SearchLog {
    constructor(keep = 200) {
        this._keep = keep;
        this._latest = []; // oldest first
        this._searches = 0;
        this._ignored = 0;
    }

    record(word, count) {
        if (this._latest.length === this._keep) this._latest.shift();
        this._latest.push(new Match(word, count));
        this._searches += count;
    }

    /** Counts a search the service turned away: a word or count it doesn't take. */
    ignored() {
        this._ignored += 1;
    }

    /** The latest n searches, newest first. */
    latest(n = 20) {
        return this._latest.slice().reverse().slice(0, n);
    }

    /** The words searched most among the latest searches, with their searches, most first. */
    busiest(n = 10) {
        const tally = new Map();
        for (const search of this._latest) tally.set(search.word, (tally.get(search.word) || 0) + search.count);
        const order = [...tally].map(([word, count]) => new Match(word, count));
        return order.sort(compare).slice(0, n);
    }

    totals() {
        return { searches: this._searches, ignored: this._ignored };
    }
}

module.exports = { SearchLog };
