/**
 * @param {number[][]} people
 * @return {boolean}
 */
function commonFreeTime(people) {
    const k = people.length;
    const events = [];
    for (const flat of people) {
        const spans = [];
        for (let i = 0; i + 1 < flat.length; i += 2) spans.push([flat[i], flat[i + 1]]);
        spans.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
        const merged = [];
        for (const [s, e] of spans) {
            if (merged.length && s <= merged[merged.length - 1][1]) {
                merged[merged.length - 1][1] = Math.max(merged[merged.length - 1][1], e);
            } else {
                merged.push([s, e]);
            }
        }
        for (const [s, e] of merged) {
            events.push([s, 1]);
            events.push([e + 1, -1]);
        }
    }
    events.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    let cur = 0;
    for (const [, d] of events) {
        cur += d;
        if (cur === k) return true;
    }
    return false;
}
