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

/** The earliest start in [lo, hi) of a meeting of this many minutes that every person can make and that ends by hi, or null. */
function earliest(persons, minutes, lo, hi) {
    let run = 0;
    for (let t = lo; t < hi; t++) {
        if (persons.every((person) => person.nextFree(t) === t)) {
            run += 1;
            if (run === minutes) return t - minutes + 1;
        } else {
            run = 0;
        }
    }
    return null;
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
    for (let t = lo; t <= hi - minutes; t++) {
        const able = persons.filter((person) => person.nextFree(t) === t && person.freeUntil(t) - t >= minutes).length;
        if (able >= need) return t;
    }
    return null;
}

module.exports = { groupFree, earliest, earliestQuorum };
