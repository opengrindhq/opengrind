/**
 * @param {number[][]} intervals
 * @return {number}
 */
function removeCoveredIntervals(intervals) {
    let kept = 0;
    for (let i = 0; i < intervals.length; i++) {
        const [start, end] = intervals[i];
        let cover = -1;  // the position of the first interval found that covers this one
        for (let j = 0; j < intervals.length; j++) {
            if (j !== i && intervals[j][0] <= start && end <= intervals[j][1]) {
                cover = j;
                break;
            }
        }
        if (cover === -1) kept++;
    }
    return kept;
}
