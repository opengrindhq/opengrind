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

/**
 * The earliest start in [lo, hi) of a meeting of this many minutes that every person can make and that ends by hi,
 * or null.
 *
 * It jumps instead of stepping: everyone's next free minute, then the first minute any of them stops being free.
 * Each jump passes at least one busy time or the end of someone's working day.
 */
function earliest(persons, minutes, lo, hi) {
    let t = lo;
    while (t + minutes <= hi) {
        let settled = false;
        while (!settled && t + minutes <= hi) {
            settled = true;
            for (const person of persons) {
                const moved = person.nextFree(t);
                if (moved !== t) {
                    t = moved;
                    settled = false;
                }
            }
        }
        if (t + minutes > hi) return null;
        const end = Math.min(...persons.map((person) => person.freeUntil(t)));
        if (end - t >= minutes) return t;
        t = end;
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
    const steps = []; // [minute, +1 when a stretch of starts opens, -1 when it closes]
    for (const person of persons) {
        for (const [start, end] of person.free(lo, hi)) {
            steps.push([start, 1], [end, -1]);
        }
    }
    steps.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    let count = 0;
    let runStart = null;
    let k = 0;
    while (k < steps.length) {
        const time = steps[k][0];
        if (runStart !== null && time - runStart >= minutes) return runStart;
        while (k < steps.length && steps[k][0] === time) count += steps[k++][1];
        if (count >= need) {
            if (runStart === null) runStart = time;
        } else {
            runStart = null;
        }
    }
    return null;
}

module.exports = { groupFree, earliest, earliestQuorum };
