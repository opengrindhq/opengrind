/**
 * @param {number[][]} intervals
 * @return {number[][]}
 */
function merge(intervals) {
    const sorted = intervals.map((p) => [p[0], p[1]]).sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    const out = [];
    for (const [start, end] of sorted) {
        if (out.length > 0 && start <= out[out.length - 1][1]) {
            out[out.length - 1][1] = Math.max(out[out.length - 1][1], end);
        } else {
            out.push([start, end]);
        }
    }
    return out;
}
