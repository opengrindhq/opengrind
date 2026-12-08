/**
 * @param {number[]} nums
 * @param {number[][]} edges
 * @return {number}
 */
function minimumScore(nums, edges) {
    const n = nums.length;
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    // Root the tree at node 0. Each subtree is one contiguous block of this visiting order.
    const parent = new Array(n).fill(-1);
    const position = new Array(n).fill(0);
    const order = [];
    const size = new Array(n).fill(1);
    const subtreeXor = nums.slice();
    const seen = new Array(n).fill(false);
    seen[0] = true;
    const stack = [0];
    while (stack.length > 0) {
        const u = stack.pop();
        position[u] = order.length;
        order.push(u);
        for (const w of adj[u]) {
            if (!seen[w]) {
                seen[w] = true;
                parent[w] = u;
                stack.push(w);
            }
        }
    }
    for (let i = n - 1; i >= 0; i--) {
        const u = order[i], p = parent[u];
        if (p >= 0) {
            size[p] += size[u];
            subtreeXor[p] ^= subtreeXor[u];
        }
    }
    const total = subtreeXor[0];
    const below = (u, v) => position[u] <= position[v] && position[v] < position[u] + size[u];

    let best = Infinity;
    for (let u = 1; u < n; u++) {
        for (let v = u + 1; v < n; v++) {
            let parts;
            if (below(u, v)) {
                parts = [subtreeXor[v], subtreeXor[u] ^ subtreeXor[v], total ^ subtreeXor[u]];
            } else if (below(v, u)) {
                parts = [subtreeXor[u], subtreeXor[v] ^ subtreeXor[u], total ^ subtreeXor[v]];
            } else {
                parts = [subtreeXor[u], subtreeXor[v], total ^ subtreeXor[u] ^ subtreeXor[v]];
            }
            best = Math.min(best, Math.max(...parts) - Math.min(...parts));
        }
    }
    return best;
}
