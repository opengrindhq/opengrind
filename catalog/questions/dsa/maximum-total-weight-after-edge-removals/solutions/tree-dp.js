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
        const node = stack.pop();
        order.push(node);
        for (const [u] of adj[node]) {
            if (!seen[u]) {
                seen[u] = true;
                parent[u] = node;
                stack.push(u);
            }
        }
    }
    // removed[v]: best total in v's part of the tree when the edge to its parent is removed.
    // kept[v]: the same, when the edge to its parent is kept, so v has one slot fewer for its child edges.
    const removed = new Array(n).fill(0);
    const kept = new Array(n).fill(0);
    for (let idx = n - 1; idx >= 0; idx--) {
        const v = order[idx];
        let base = 0;
        const gains = [];
        for (const [u, w] of adj[v]) {
            if (u === parent[v]) continue;
            const withEdge = kept[u] + w;
            const withoutEdge = removed[u];
            base += withoutEdge;
            const gain = withEdge - withoutEdge;
            gains.push(gain);
        }
        gains.sort((x, y) => y - x);
        let allSlots = base;
        let oneFewer = base;
        for (let i = 0; i < gains.length && gains[i] > 0; i++) {
            if (i < k) allSlots += gains[i];
            if (i < k - 1) oneFewer += gains[i];
        }
        removed[v] = allSlots;
        kept[v] = oneFewer;
    }
    return removed[0];
}
