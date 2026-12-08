'use strict';
// Finding time that suits a whole group.
const intervals = require('./intervals.js');

/** The times in [lo, hi) when every one of the persons is working and not busy, in time order. */
function groupFree(persons, lo, hi) {
    let free = null;
    for (const person of persons) {
        const theirs = person.free(lo, hi);
        free = free === null ? theirs : intervals.intersect(free, theirs);
        if (free.length === 0) return [];
    }
    return free ?? [];
}

/** The start of the first window that has room for a meeting of this many minutes, or null. */
function firstFit(windows, minutes) {
    for (const [start, end] of windows) {
        if (end - start > minutes) return start;
    }
    return null;
}

/** The earliest start in [lo, hi) of a meeting of this many minutes that every person can make and that ends by hi. */
function earliest(persons, minutes, lo, hi) {
    return firstFit(groupFree(persons, lo, hi), minutes);
}

module.exports = { groupFree, firstFit, earliest };
