/**
 * @param {number[]} coins
 * @param {number[][]} edges
 * @return {number}
 */
function collectTheCoins(coins, edges) {
    const n = coins.length;
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    let best = 2 * (n - 1);
    for (let start = 0; start < n; start++) {
        // List each vertex with its parent, outward from start, so a vertex comes after its parent.
        const order = [[start, -1]];
        for (const [v, parent] of order) {
            for (const u of adj[v]) {
                if (u !== parent) order.push([u, v]);
            }
        }
        // below[v]: edges from v out to the farthest coin past it, or a negative number when there is none.
        const below = coins.map((c) => (c === 1 ? 0 : -n));
        for (let i = n - 1; i > 0; i--) {
            const [v, parent] = order[i];
            below[parent] = Math.max(below[parent], below[v] + 1);
        }
        // When that coin is two or more edges past v, it can't be collected from v's parent: step onto v.
        const walked = [];
        for (let i = 1; i < n; i++) {
            const v = order[i][0];
            if (below[v] >= 2) walked.push(v);
        }
        const moves = 2 * walked.length;
        best = Math.min(best, moves);
    }
    return best;
}
