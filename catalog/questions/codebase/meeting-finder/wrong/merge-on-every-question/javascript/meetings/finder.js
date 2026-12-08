'use strict';
// Finding time that suits a whole group, or enough of it.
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
        if (end - start >= minutes) return start;
    }
    return null;
}

/** The earliest start in [lo, hi) of a meeting of this many minutes that every person can make and that ends by hi. */
function earliest(persons, minutes, lo, hi) {
    return firstFit(groupFree(persons, lo, hi), minutes);
}

/**
 * The earliest start in [lo, hi) of a meeting of this many minutes, ending by hi, that at least `need` of the
 * persons can make, each of them free for the whole meeting. Null when there is none.
 *
 * A person free from s to e can start the meeting at any minute from s to e - minutes. Those stretches of possible
 * starts never overlap for one person, so counting them across people counts who can make a meeting at that start.
 */
function earliestQuorum(persons, need, minutes, lo, hi) {
    if (need > persons.length) return null;
    const steps = []; // [minute, +1 when a stretch of starts opens, -1 when it closes]
    for (const person of persons) {
        for (const [start, end] of person.free(lo, hi)) {
            if (end - start >= minutes) {
                steps.push([start, 1], [end - minutes + 1, -1]);
            }
        }
    }
    steps.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    let count = 0;
    for (const [time, step] of steps) {
        count += step;
        if (count >= need) return time;
    }
    return null;
}

module.exports = { groupFree, firstFit, earliest, earliestQuorum };
