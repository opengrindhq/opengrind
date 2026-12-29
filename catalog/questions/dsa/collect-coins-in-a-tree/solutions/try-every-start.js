/**
 * @param {number[]} coins
 * @param {number[][]} edges
 * @return {number}
 */
function collectCoins(coins, edges) {
    const n = coins.length;
    const adj = Array.from({length: n}, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }
    let best = 2 * n;
    for (let start = 0; start < n; start++) {
        const dist = new Array(n).fill(0);
        const parent = new Array(n).fill(-1);
        const order = [start];
        let last = start;
        for (const node of order) {
            if (coins[node] === 1) last = node;  // nearest nodes come first, so this ends on a farthest coin
            for (const near of adj[node]) {
                if (near !== parent[node]) {
                    parent[near] = node;
                    dist[near] = dist[node] + 1;
                    order.push(near);
                }
            }
        }
        // An edge is needed when a coin lies past it, seen from start.
        const hasCoin = coins.slice();
        let needed = 0;
        for (let i = n - 1; i > 0; i--) {  // farthest first, without the start
            const node = order[i];
            if (hasCoin[node] === 1) {
                needed++;
                hasCoin[parent[node]] = 1;
            }
        }
        const once = dist[last];
        const moves = 2 * needed - once;
        best = Math.min(best, moves);
    }
    return best;
}
