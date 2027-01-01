/**
 * @param {number} n
 * @param {number} k
 * @param {number[][]} queries
 * @return {number}
 */
function candlesHeight(n, k, queries) {
    const heights = new Array(n + 1).fill(0);
    for (const [left, right] of queries) {
        for (let i = left; i <= right; i++) heights[i]++;
    }
    let best = 0;
    for (const [left, right] of queries) {
        const after = heights.slice();
        for (let i = left; i <= right; i++) after[i]--;
        let count = 0;
        for (let i = 1; i <= n; i++) {
            if (after[i] === k) count++;
        }
        best = Math.max(best, count);
    }
    return best;
}
