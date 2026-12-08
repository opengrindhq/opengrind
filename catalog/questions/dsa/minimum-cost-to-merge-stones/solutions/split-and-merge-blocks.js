/**
 * @param {number[]} stones
 * @param {number} k
 * @return {number}
 */
function mergeStones(stones, k) {
    const n = stones.length;
    if ((n - 1) % (k - 1) !== 0) return -1;
    const prefix = [0];
    for (const x of stones) prefix.push(prefix[prefix.length - 1] + x);
    // best[i][j]: the least cost to merge piles i to j, when that stretch is long enough to end as one pile.
    const best = Array.from({ length: n }, () => new Array(n).fill(0));
    for (let len = 2; len <= n; len++) {
        for (let i = 0; i + len - 1 < n; i++) {
            const j = i + len - 1;
            let cost = Infinity;
            for (let m = i; m < j; m += k - 1) cost = Math.min(cost, best[i][m] + best[m + 1][j]);
            if ((len - 1) % (k - 1) === 0) cost += prefix[j + 1] - prefix[i];
            best[i][j] = cost;
        }
    }
    return best[0][n - 1];
}
