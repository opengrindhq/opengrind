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
    // A joined pair's plain sum counts its shared roads twice. Keep the sums and the true loads, both sorted.
    const sums = [], trueLoads = [];
    for (const [key, both] of shared) {
        const a = Math.floor(key / (n + 1)), b = key % (n + 1);
        const joinedSum = degree[a] + degree[b];
        const load = joinedSum - both;
        sums.push(joinedSum);
        trueLoads.push(load);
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
            const partners = hi - lo;
            const pairSum = roadCounts[lo] + roadCounts[hi];
            if (pairSum > q) {
                count += partners;
                hi--;
            } else {
                lo++;
            }
        }
        // The sweep counted joined pairs by their plain sum. Drop those whose true load is at most q.
        const bySum = countGreater(sums, q);
        const byLoad = countGreater(trueLoads, q);
        const wrong = bySum - byLoad;
        const answer = count - wrong;
        return answer;
    });
}
