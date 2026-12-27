/**
 * @param {number[]} vals
 * @param {number[][]} edges
 * @return {number}
 */
function numberOfGoodPaths(vals, edges) {
    const n = vals.length;
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    // Every single node counts. Each pair of equal nodes is counted once, from the end with the smaller index.
    let total = n;
    for (let start = 0; start < n; start++) {
        const limit = vals[start];
        const partners = [];
        const seen = new Set([start]);
        const stack = [start];
        while (stack.length > 0) {
            const u = stack.pop();
            if (u > start && vals[u] === limit) partners.push(u);
            for (const v of adj[u]) {
                // Never enter a node bigger than the start: a path through it can't be good.
                if (!seen.has(v) && vals[v] <= limit) {
                    seen.add(v);
                    stack.push(v);
                }
            }
        }
        total += partners.length;
    }
    return total;
}
