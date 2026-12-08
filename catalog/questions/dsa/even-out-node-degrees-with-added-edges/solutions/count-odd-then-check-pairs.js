/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {boolean}
 */
function isPossible(n, edges) {
    const adj = Array.from({ length: n + 1 }, () => new Set());
    for (const [a, b] of edges) {
        adj[a].add(b);
        adj[b].add(a);
    }
    const odd = [];
    for (let v = 1; v <= n; v++) {
        if (adj[v].size % 2 === 1) {
            odd.push(v);
        }
    }
    if (odd.length === 0) {
        return true;
    }
    if (odd.length === 2) {
        const [u, v] = odd;
        if (!adj[u].has(v)) {
            return true;
        }
        // Both new edges must meet at a third node that is not joined to either one yet.
        const taken = new Set([...adj[u], ...adj[v], u, v]);
        return taken.size < n;
    }
    if (odd.length === 4) {
        const [a, b, c, d] = odd;
        return (!adj[a].has(b) && !adj[c].has(d))
            || (!adj[a].has(c) && !adj[b].has(d))
            || (!adj[a].has(d) && !adj[b].has(c));
    }
    return false;
}
