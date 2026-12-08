'use strict';
// One person's calendar: their working hours and the times they're busy.
const intervals = require('./intervals.js');
const { Hours } = require('./hours.js');

class Person {
    constructor(name) {
        this.name = name;
        this.hours = new Hours();
        this.busy = []; // [start, end] pairs, in the order they were added
    }

    /** Replaces the working hours, for every day. */
    setHours(start, end) {
        this.hours = new Hours(start, end);
    }

    /** Marks [start, end) busy. A busy time that ends at or before it starts is ignored. */
    addBusy(start, end) {
        if (start < end) this.busy.push([start, end]);
    }

    /** The times in [lo, hi) when this person is working and not busy, in time order. */
    free(lo, hi) {
        return intervals.subtract(this.hours.windows(lo, hi), intervals.merge(this.busy));
    }
}

module.exports = { Person };
