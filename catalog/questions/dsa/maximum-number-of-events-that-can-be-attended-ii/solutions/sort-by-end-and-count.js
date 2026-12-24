/**
 * @param {number[][]} events
 * @param {number} k
 * @return {number}
 */
function maxValue(events, k) {
    const ordered = [...events].sort((a, b) => a[1] - b[1]);
    const n = ordered.length;
    const ends = ordered.map((e) => e[1]);
    // The events that end before this one starts are exactly the first ones in the sorted order.
    const before = ordered.map(([start]) => {
        let lo = 0, hi = n;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (ends[mid] < start) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    });
    let prev = new Array(n + 1).fill(0);  // prev[b]: best total from the first b events, with one fewer pick
    for (let count = 1; count <= k; count++) {
        const cur = new Array(n + 1).fill(0);
        for (let i = 0; i < n; i++) {
            const box = before[i];
            const earlier = prev[box];  // best total that can come before this event
            const take = ordered[i][2] + earlier;
            const skip = cur[i];
            cur[i + 1] = Math.max(take, skip);
        }
        prev = cur;
    }
    return prev[n];
}
