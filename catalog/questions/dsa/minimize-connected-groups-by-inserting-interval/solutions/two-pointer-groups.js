/**
 * @param {number[][]} intervals
 * @param {number} k
 * @return {number}
 */
function minGroups(intervals, k) {
    const items = [...intervals].sort((a, b) => a[0] - b[0]);
    const merged = [];
    for (const [lo, hi] of items) {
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
        j = Math.max(j, i);
        while (j + 1 < groups && merged[j + 1][0] - merged[i][1] <= k) {
            j++;
        }
        best = Math.max(best, j - i + 1);
    }
    return groups - best + 1;
}
