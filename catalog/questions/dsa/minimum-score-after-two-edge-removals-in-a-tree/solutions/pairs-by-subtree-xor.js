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
    const end = new Array(n).fill(0);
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
    // Backwards, so every node below has already been folded in when a node's turn comes.
    for (let i = n - 1; i >= 0; i--) {
        const node = order[i], p = parent[node];
        end[node] = position[node] + size[node];
        if (p >= 0) {
            size[p] += size[node];
            subtreeXor[p] ^= subtreeXor[node];
        }
    }
    const total = subtreeXor[0];
    // True when node v lies inside the subtree of node u.
    const below = (u, v) => position[u] <= position[v] && position[v] < end[u];

    let best = Infinity;
    for (let u = 1; u < n - 1; u++) {
        for (let v = u + 1; v < n; v++) {
            let pieceU, pieceV, rest;
            if (below(u, v)) {
                // v hangs below u, so u's piece is its subtree without v's.
                pieceU = subtreeXor[u] ^ subtreeXor[v];
                pieceV = subtreeXor[v];
                rest = total ^ subtreeXor[u];
            } else if (below(v, u)) {
                pieceU = subtreeXor[u];
                pieceV = subtreeXor[v] ^ subtreeXor[u];
                rest = total ^ subtreeXor[v];
            } else {
                pieceU = subtreeXor[u];
                pieceV = subtreeXor[v];
                rest = total ^ subtreeXor[u] ^ subtreeXor[v];
            }
            const high = Math.max(pieceU, pieceV, rest);
            const low = Math.min(pieceU, pieceV, rest);
            const score = high - low;
            best = Math.min(best, score);
        }
    }
    return best;
}
