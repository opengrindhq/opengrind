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
    // Try every first group, and extend the run as far as k allows.
    for (let i = 0; i < groups; i++) {
        const reach = merged[i][1] + k;
        for (let j = i; j < groups; j++) {
            if (merged[j][0] > reach) {
                break;
            }
            const size = j - i + 1;
            best = Math.max(best, size);
        }
    }
    return groups - best + 1;
}
