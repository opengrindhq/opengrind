function findMinHeightTrees(n, edges) {
    if (n <= 2) {
        return Array.from({length: n}, (_, v) => v);
    }
    const adj = Array.from({length: n}, () => new Set());
    for (const [a, b] of edges) {
        adj[a].add(b);
        adj[b].add(a);
    }
    let leaves = [];
    for (let v = 0; v < n; v++) {
        if (adj[v].size === 1) leaves.push(v);
    }

    let remaining = n;
    // Each round removes every current leaf. Stop once one or two nodes are left: those are the centre.
    while (remaining > 2) {
        remaining -= leaves.length;
        const nextLeaves = [];
        for (const leaf of leaves) {
            for (const neighbour of adj[leaf]) {
                adj[neighbour].delete(leaf);
                if (adj[neighbour].size === 1) nextLeaves.push(neighbour);
            }
        }
        leaves = nextLeaves;
    }
    return leaves;
}
