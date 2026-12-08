/**
 * @param {number[]} houses
 * @param {number} k
 * @return {number}
 */
function minDistance(houses, k) {
    const h = [...houses].sort((a, b) => a - b);
    const n = h.length;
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
    const best = Array.from({ length: k + 1 }, () => new Array(n + 1).fill(none));
    best[0][0] = 0;
    for (let j = 1; j <= k; j++) {
        for (let i = j; i <= n; i++) {
            for (let start = j - 1; start < i; start++) {
                best[j][i] = Math.min(best[j][i], best[j - 1][start] + cost[start][i - 1]);
            }
        }
    }
    return best[k][n];
}
