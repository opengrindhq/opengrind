/**
 * @param {number} n
 * @param {number[][]} roads
 * @return {number}
 */
function maximalNetworkRank(n, roads) {
    const degree = new Array(n).fill(0);
    const joined = new Set();  // a pair is kept as one number: smaller city * n + larger city
    for (const [a, b] of roads) {
        degree[a]++;
        degree[b]++;
        joined.add(Math.min(a, b) * n + Math.max(a, b));
    }
    let best = 0;
    for (let x = 0; x < n; x++) {
        for (let y = x + 1; y < n; y++) {
            const pair = x * n + y;
            const total = degree[x] + degree[y];
            const shared = joined.has(pair) ? 1 : 0;
            const rank = total - shared;  // the shared road was counted at both ends
            best = Math.max(best, rank);
        }
    }
    return best;
}
