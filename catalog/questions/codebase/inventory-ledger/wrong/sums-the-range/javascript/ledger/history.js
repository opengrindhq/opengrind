'use strict';
// Cost of goods: what left the shelves and what came back, day by day.

/**
 * One item's shipments and returns in day order, each with its cost in cents: plus for goods out, minus for goods
 * back. totals[i] is the sum of the first i + 1 amounts, so any run of days costs two lookups.
 */
class CostHistory {
    constructor() {
        this.days = [];
        this.totals = [];
    }

    record(day, amount) {
        this.days.push(day);
        this.totals.push(amount);
    }

    /** Forgets the latest amount, when the move that recorded it is undone. */
    dropLast() {
        this.days.pop();
        this.totals.pop();
    }

    /** The cost of goods from day start to day end, both days included. */
    between(start, end) {
        if (start > end) return 0;
        let total = 0;
        for (let i = this._firstAfter(start, true), last = this._firstAfter(end, false); i < last; i++) total += this.totals[i];
        return total;
    }

    _before(i) {
        return i === 0 ? 0 : this.totals[i - 1];
    }

    /** Position of the first entry after the day (or on or after it when onTheDay), or the entry count. */
    _firstAfter(day, onTheDay) {
        let lo = 0;
        let hi = this.days.length;
        while (lo < hi) {
            const mid = (lo + hi) >>> 1;
            const here = this.days[mid];
            if (here < day || (here === day && !onTheDay)) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}

module.exports = { CostHistory };
