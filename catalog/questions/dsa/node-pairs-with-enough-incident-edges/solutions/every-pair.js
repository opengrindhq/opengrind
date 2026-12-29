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
    const answers = [];
    for (const q of queries) {
        let count = 0;
        for (let a = 1; a <= n; a++) {
            for (let b = a + 1; b <= n; b++) {
                const both = shared.get(a * (n + 1) + b) || 0;
                const load = degree[a] + degree[b] - both;
                if (load > q) {
                    count++;
                }
            }
        }
        answers.push(count);
    }
    return answers;
}
