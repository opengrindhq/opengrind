function findMinHeightTrees(n, edges) {
    const adj = Array.from({length: n}, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }

    const heights = [];
    let best = n;
    for (let root = 0; root < n; root++) {
        // Walk outward from this root, so nodes join `order` from nearest to farthest.
        const depth = new Array(n).fill(-1);
        depth[root] = 0;
        const order = [root];
        for (const node of order) {
            for (const neighbour of adj[node]) {
                if (depth[neighbour] === -1) {
                    depth[neighbour] = depth[node] + 1;
                    order.push(neighbour);
                }
            }
        }
        const far = order[order.length - 1];
        const height = depth[far];
        heights.push(height);
        best = Math.min(best, height);
    }

    const roots = [];
    for (let root = 0; root < n; root++) {
        if (heights[root] === best) roots.push(root);
    }
    return roots;
}
