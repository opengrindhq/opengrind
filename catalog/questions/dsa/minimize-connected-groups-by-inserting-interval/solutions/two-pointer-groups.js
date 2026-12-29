/**
 * @param {number[][]} intervals
 * @param {number} k
 * @return {number}
 */
function minGroups(intervals, k) {
    const ordered = [...intervals].sort((a, b) => a[0] - b[0]);
    const merged = [];
    for (const [lo, hi] of ordered) {
        if (merged.length && lo <= merged[merged.length - 1][1]) {
            const last = merged[merged.length - 1];
            last[1] = Math.max(last[1], hi);
        } else {
            merged.push([lo, hi]);
        }
    }
    const groups = merged.length;
    let best = 1;
    let j = 0;
    for (let i = 0; i < groups; i++) {
        // Starting where group i ends, the new interval gets as far as reach.
        const reach = merged[i][1] + k;
        j = Math.max(j, i);
        while (j + 1 < groups && merged[j + 1][0] <= reach) {
            j++;
        }
        const size = j - i + 1;
        best = Math.max(best, size);
    }
    // Joining best groups into one removes best - 1 groups.
    return groups - best + 1;
}
