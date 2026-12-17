/**
 * @param {number[][]} intervals
 * @return {number}
 */
function minRooms(intervals) {
    const n = intervals.length;
    const starts = intervals.map(iv => iv[0]).sort((a, b) => a - b);
    const ends = intervals.map(iv => iv[1]).sort((a, b) => a - b);
    let busy = 0, best = 0, i = 0, j = 0;
    while (i < n) {
        const start = starts[i], end = ends[j];
        if (start < end) { // at a tie the end goes first
            busy++;
            best = Math.max(best, busy);
            i++;
        } else {
            busy--;
            j++;
        }
    }
    return best;
}
