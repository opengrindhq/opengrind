/**
 * @param {number[]} houses
 * @param {number} k
 * @return {number}
 */
function minDistance(houses, k) {
    const h = [...houses].sort((a, b) => a - b);
    const n = h.length;
    // cost[l][r] is the total walk when houses l through r share one mailbox at their middle house.
    const cost = Array.from({ length: n }, () => new Array(n).fill(0));
    for (let l = 0; l < n; l++) {
        for (let r = l; r < n; r++) {
            const mid = h[(l + r) >> 1];
            let total = 0;
            for (let t = l; t <= r; t++) total += Math.abs(h[t] - mid);
            cost[l][r] = total;
        }
    }
    const none = Infinity;
    // best[j][i] is the least total walk for the first i houses using j mailboxes.
    const best = Array.from({ length: k + 1 }, () => new Array(n + 1).fill(none));
    best[0][0] = 0;
    for (let j = 1; j <= k; j++) {
        for (let i = j; i <= n; i++) {
            for (let start = j - 1; start < i; start++) {
                // The last block is houses start through i - 1. The houses before it use one mailbox fewer.
                const before = best[j - 1][start];
                const walk = cost[start][i - 1];
                const total = before + walk;
                if (total < best[j][i]) best[j][i] = total;
            }
        }
    }
    return best[k][n];
}
