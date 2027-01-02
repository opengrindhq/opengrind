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
        // Both new edges must meet at a third node joined to neither. u and v rule themselves out: they are joined.
        for (let w = 1; w <= n; w++) {
            const free = !adj[u].has(w) && !adj[v].has(w);
            if (free) {
                return true;
            }
        }
        return false;
    }
    if (odd.length === 4) {
        const [a, b, c, d] = odd;
        const pairings = [[a, b, c, d], [a, c, b, d], [a, d, b, c]];
        for (const [p, q, r, s] of pairings) {
            const free = !adj[p].has(q) && !adj[r].has(s);
            if (free) {
                return true;
            }
        }
    }
    return false;
}
