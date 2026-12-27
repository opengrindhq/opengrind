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
        for (const [start, end] of spans) {
            if (merged.length && start <= merged[merged.length - 1][1]) {
                merged[merged.length - 1][1] = Math.max(merged[merged.length - 1][1], end);
            } else {
                merged.push([start, end]);
            }
        }
        for (const [start, end] of merged) {
            events.push([start, 1]);
            // The end itself is still free time, so this person is gone one moment later.
            events.push([end + 1, -1]);
        }
    }
    const ordered = [...events].sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    let free = 0;
    for (const [, change] of ordered) {
        free += change;
        if (free === k) return true;
    }
    return false;
}
