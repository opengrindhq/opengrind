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
    const missing = [];
    for (let a = 1; a <= n; a++) {
        for (let b = a + 1; b <= n; b++) {
            if (!adj[a].has(b)) {
                missing.push([a, b]);
            }
        }
    }
    for (let i = 0; i < missing.length; i++) {
        // When j is i, only one edge is added.
        for (let j = i; j < missing.length; j++) {
            const added = j === i ? [missing[i]] : [missing[i], missing[j]];
            const left = new Set(odd);
            for (const newEdge of added) {
                for (const end of newEdge) {
                    // A new edge flips each of its ends between odd and even.
                    if (left.has(end)) {
                        left.delete(end);
                    } else {
                        left.add(end);
                    }
                }
            }
            if (left.size === 0) {
                return true;
            }
        }
    }
    return false;
}
