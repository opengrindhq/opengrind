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
        const walked = [];
        for (let i = n - 1; i > 0; i--) {
            const [v, parent] = order[i];
            below[parent] = Math.max(below[parent], below[v] + 1);
            // That coin is three or more edges from the parent: the walk must step onto v.
            if (below[v] >= 2) walked.push(v);
        }
        const moves = 2 * walked.length;
        best = Math.min(best, moves);
    }
    return best;
}
