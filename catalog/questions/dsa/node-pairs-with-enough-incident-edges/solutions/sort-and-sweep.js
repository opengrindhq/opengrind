/**
 * @param {number} n
 * @param {number[][]} edges
 * @param {number[]} queries
 * @return {number[]}
 */
function countPairs(n, edges, queries) {
    const degree = new Array(n + 1).fill(0);
    const shared = new Map();
    for (const [u, v] of edges) {
        degree[u]++;
        degree[v]++;
        const key = Math.min(u, v) * (n + 1) + Math.max(u, v);
        shared.set(key, (shared.get(key) || 0) + 1);
    }
    const roadCounts = degree.slice(1).sort((x, y) => x - y);
    const sums = [], trueLoads = [];
    for (const [key, c] of shared) {
        const a = Math.floor(key / (n + 1)), b = key % (n + 1);
        const s = degree[a] + degree[b];
        sums.push(s);
        trueLoads.push(s - c);
    }
    sums.sort((x, y) => x - y);
    trueLoads.sort((x, y) => x - y);
    const countGreater = (sorted, q) => {
        let lo = 0, hi = sorted.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (sorted[mid] > q) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return sorted.length - lo;
    };
    return queries.map((q) => {
        let count = 0;
        let lo = 0, hi = n - 1;
        while (lo < hi) {
            if (roadCounts[lo] + roadCounts[hi] > q) {
                count += hi - lo;
                hi--;
            } else {
                lo++;
            }
        }
        count -= countGreater(sums, q) - countGreater(trueLoads, q);
        return count;
    });
}
