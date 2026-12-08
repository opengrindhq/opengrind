/**
 * @param {number[][]} events
 * @param {number} k
 * @return {number}
 */
function maxValue(events, k) {
    const ordered = [...events].sort((a, b) => a[1] - b[1]);
    const n = ordered.length;
    // The events that end before this one starts are exactly the first ones in the sorted order.
    const before = ordered.map(([start]) => {
        let lo = 0, hi = n;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (ordered[mid][1] < start) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    });
    let prev = new Array(n + 1).fill(0);
    for (let c = 0; c < k; c++) {
        const cur = new Array(n + 1).fill(0);
        for (let i = 0; i < n; i++) {
            cur[i + 1] = Math.max(cur[i], ordered[i][2] + prev[before[i]]);
        }
        prev = cur;
    }
    return prev[n];
}
