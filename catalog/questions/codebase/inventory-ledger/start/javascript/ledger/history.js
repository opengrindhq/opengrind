'use strict';
// Cost of goods: what left the shelves and what came back, day by day.

/** One item's shipments and returns in day order, each with its cost in cents: plus for goods out, minus for goods back. */
class CostHistory {
    constructor() {
        this.days = [];
        this.amounts = [];
    }

    record(day, amount) {
        this.days.push(day);
        this.amounts.push(amount);
    }

    /** The cost of goods from day start to day end. */
    between(start, end) {
        if (start > end) return 0;
        const first = this._firstOnOrAfter(start);
        const last = this._firstOnOrAfter(end);
        let total = 0;
        for (let i = first; i < last; i++) total += this.amounts[i];
        return total;
    }

    /** Position of the first entry on or after the day, or the entry count. */
    _firstOnOrAfter(day) {
        let lo = 0;
        let hi = this.days.length;
        while (lo < hi) {
            const mid = (lo + hi) >>> 1;
            if (this.days[mid] < day) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}

module.exports = { CostHistory };
