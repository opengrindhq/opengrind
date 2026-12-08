/**
 * @param {number[][]} edges
 * @param {number} k
 * @return {number}
 */
function maximizeSumOfWeights(edges, k) {
    const n = edges.length + 1;
    const adj = Array.from({ length: n }, () => []);
    for (const [u, v, w] of edges) {
        adj[u].push([v, w]);
        adj[v].push([u, w]);
    }
    // Walk the tree from node 0 without recursion, so a long path cannot overflow the stack.
    const parent = new Array(n).fill(-1);
    const seen = new Array(n).fill(false);
    const order = [];
    const stack = [0];
    seen[0] = true;
    while (stack.length) {
        const v = stack.pop();
        order.push(v);
        for (const [u] of adj[v]) {
            if (!seen[u]) {
                seen[u] = true;
                parent[u] = v;
                stack.push(u);
            }
        }
    }
    // freeBest[v]: the parent edge of v is removed. keptBest[v]: it is kept, so v may keep one fewer child edge.
    const freeBest = new Array(n).fill(0);
    const keptBest = new Array(n).fill(0);
    for (let idx = n - 1; idx >= 0; idx--) {
        const v = order[idx];
        let base = 0;
        const gains = [];
        for (const [u, w] of adj[v]) {
            if (u === parent[v]) continue;
            base += freeBest[u];
            gains.push(keptBest[u] + w - freeBest[u]);
        }
        gains.sort((x, y) => y - x);
        let a = base;
        let b = base;
        for (let i = 0; i < gains.length && gains[i] > 0; i++) {
            if (i < k) a += gains[i];
            if (i < k - 1) b += gains[i];
        }
        freeBest[v] = a;
        keptBest[v] = b;
    }
    return freeBest[0];
}
