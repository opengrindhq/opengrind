/**
 * @param {number} n
 * @param {number[][]} edges
 * @param {number} source
 * @return {number}
 */
function countPaths(n, edges, source) {
    const MOD = 1000000007;
    const adj = Array.from({length: n + 1}, () => []);
    const indeg = new Array(n + 1).fill(0);
    for (const [a, b] of edges) {
        adj[a].push(b);
        indeg[b]++;
    }
    const order = [];
    for (let v = 1; v <= n; v++) if (indeg[v] === 0) order.push(v);
    for (let i = 0; i < order.length; i++) {
        for (const w of adj[order[i]]) {
            if (--indeg[w] === 0) order.push(w);
        }
    }
    const ways = new Array(n + 1).fill(0);
    ways[source] = 1;
    for (const v of order) {
        if (ways[v] === 0) continue;
        for (const w of adj[v]) ways[w] = (ways[w] + ways[v]) % MOD;
    }
    let total = 0;
    for (let v = 1; v <= n; v++) total = (total + ways[v]) % MOD;
    return total;
}
