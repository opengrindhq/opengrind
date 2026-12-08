/**
 * @param {number[][]} intervals
 * @return {number}
 */
function removeCoveredIntervals(intervals) {
    const order = intervals.slice().sort((x, y) => (x[0] - y[0]) || (y[1] - x[1]));
    let kept = 0, furthest = -1;
    for (const [, end] of order) {
        if (end > furthest) {
            kept++;
            furthest = end;
        }
    }
    return kept;
}
