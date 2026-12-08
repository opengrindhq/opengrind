/**
 * @param {number[][]} intervals
 * @param {number} k
 * @return {number}
 */
function maxOverlappingInWindow(intervals, k) {
    const marks = [];
    for (const [start, end] of intervals) {
        marks.push([start - k, 1]);
        marks.push([end + 1, -1]);
    }
    marks.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    let best = 0, current = 0;
    for (const [, change] of marks) {
        current += change;
        best = Math.max(best, current);
    }
    return best;
}
