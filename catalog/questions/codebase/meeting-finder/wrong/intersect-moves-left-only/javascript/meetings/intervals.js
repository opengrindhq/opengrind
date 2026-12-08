'use strict';
// Lists of intervals of time.
//
// An interval is a [start, end] pair of minutes. It holds start and every minute up to end, but not end itself, so
// [600, 660] is 10:00 to 11:00 and 11:00 is outside it. Lists are kept in time order.

/** The same minutes as the given intervals, in time order, with overlapping and touching intervals joined. */
function merge(list) {
    const sorted = [...list].sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    const out = [];
    for (const [start, end] of sorted) {
        const last = out[out.length - 1];
        if (last !== undefined && start <= last[1]) {
            last[1] = Math.max(last[1], end);
        } else {
            out.push([start, end]);
        }
    }
    return out;
}

/**
 * The parts of the windows that no busy interval covers.
 *
 * Both lists are in time order, and busy is merged: no two of its intervals overlap or touch.
 */
function subtract(windows, busy) {
    const out = [];
    let first = 0;
    for (const [from, to] of windows) {
        while (first < busy.length && busy[first][1] <= from) first++;
        let cursor = from;
        for (let i = first; i < busy.length && busy[i][0] < to; i++) {
            if (busy[i][0] > cursor) out.push([cursor, busy[i][0]]);
            cursor = Math.max(cursor, busy[i][1]);
        }
        if (cursor < to) out.push([cursor, to]);
    }
    return out;
}

/** The minutes that are in both lists. Neither list overlaps itself. */
function intersect(a, b) {
    const out = [];
    let i = 0;
    let j = 0;
    while (i < a.length && j < b.length) {
        const start = Math.max(a[i][0], b[j][0]);
        const end = Math.min(a[i][1], b[j][1]);
        if (start < end) {
            out.push([start, end]);
            i++;
        } else if (a[i][1] <= b[j][1]) {
            i++;
        } else {
            j++;
        }
    }
    return out;
}

module.exports = { merge, subtract, intersect };
