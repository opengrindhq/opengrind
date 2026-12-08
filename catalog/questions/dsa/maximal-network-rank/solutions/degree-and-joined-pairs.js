/**
 * @param {number} n
 * @param {number[][]} roads
 * @return {number}
 */
function maximalNetworkRank(n, roads) {
    const degree = new Array(n).fill(0);
    const joined = new Set();
    for (const [a, b] of roads) {
        degree[a]++;
        degree[b]++;
        joined.add(Math.min(a, b) * n + Math.max(a, b));
    }
    let best = 0;
    for (let x = 0; x < n; x++) {
        for (let y = x + 1; y < n; y++) {
            let rank = degree[x] + degree[y];
            if (joined.has(x * n + y)) rank--;  // the shared road is counted once
            best = Math.max(best, rank);
        }
    }
    return best;
}
