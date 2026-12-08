'use strict';
// One person's calendar: their working hours and the times they're busy.
const intervals = require('./intervals.js');
const { Hours } = require('./hours.js');

/** The first index whose value is at least x, in a sorted array. */
function lowerBound(values, x) {
    let lo = 0;
    let hi = values.length;
    while (lo < hi) {
        const mid = (lo + hi) >>> 1;
        if (values[mid] < x) lo = mid + 1; else hi = mid;
    }
    return lo;
}

/** The first index whose value is more than x, in a sorted array. */
function upperBound(values, x) {
    let lo = 0;
    let hi = values.length;
    while (lo < hi) {
        const mid = (lo + hi) >>> 1;
        if (values[mid] <= x) lo = mid + 1; else hi = mid;
    }
    return lo;
}

class Person {
    constructor(name) {
        this.name = name;
        this.hours = new Hours();
        this.busy = []; // [start, end] pairs, in the order they were added
        this._starts = null; // merged on first use: starts and ends of the busy times, in time order
        this._ends = null;
    }

    get starts() {
        this._merge();
        return this._starts;
    }

    get ends() {
        this._merge();
        return this._ends;
    }

    _merge() {
        if (this._starts !== null) return;
        const merged = intervals.merge(this.busy);
        this._starts = merged.map(([start]) => start);
        this._ends = merged.map(([, end]) => end);
    }

    /** Replaces the working hours, for every day. */
    setHours(start, end) {
        this.hours = new Hours(start, end);
    }

    /** Marks [start, end) busy. A busy time that ends at or before it starts is ignored. */
    addBusy(start, end) {
        if (start < end) this.busy.push([start, end]);
    }

    /** The busy times that overlap [lo, hi), in time order. */
    busyBetween(lo, hi) {
        const out = [];
        const last = lowerBound(this.starts, hi);
        for (let k = upperBound(this.ends, lo); k < last; k++) out.push([this.starts[k], this.ends[k]]);
        return out;
    }

    /** The times in [lo, hi) when this person is working and not busy, in time order. */
    free(lo, hi) {
        return intervals.subtract(this.hours.windows(lo, hi), this.busyBetween(lo, hi));
    }

    /** The first minute at or after t when this person is working and not busy. */
    nextFree(t) {
        for (;;) {
            t = Math.max(t, this.hours.windowAt(t)[0]);
            const k = upperBound(this.starts, t) - 1;
            if (k >= 0 && this.ends[k] > t) {
                t = this.ends[k];
            } else {
                return t;
            }
        }
    }

    /** For a minute t when this person is free: the first minute after it when they aren't. */
    freeUntil(t) {
        const end = this.hours.windowAt(t)[1];
        const k = upperBound(this.starts, t);
        return k < this.starts.length ? Math.min(end, this.starts[k]) : end;
    }
}

module.exports = { Person };
