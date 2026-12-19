/**
 * @param {number[][]} intervals
 * @param {number[]} newInterval
 * @return {number[][]}
 */
function insert(intervals, newInterval) {
    const result = [];
    let start = newInterval[0], end = newInterval[1];
    let i = 0;
    const n = intervals.length;
    // Intervals that end before the new one starts stay as they are.
    while (i < n && intervals[i][1] < start) {
        result.push(intervals[i]);
        i++;
    }
    // Every interval that overlaps or touches the new one is merged into it.
    while (i < n && intervals[i][0] <= end) {
        const current = intervals[i];
        start = Math.min(start, current[0]);
        end = Math.max(end, current[1]);
        i++;
    }
    result.push([start, end]);
    // The rest start after the merged interval ends, so they are copied unchanged.
    while (i < n) {
        result.push(intervals[i]);
        i++;
    }
    return result;
}
