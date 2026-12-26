function reachableNodes(n, edges, restricted) {
    const blocked = new Set(restricted);
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }

    // Find each node's parent with a search from node 0.
    const parent = new Array(n).fill(-1);
    const seen = new Array(n).fill(false);
    seen[0] = true;
    const queue = [0];
    for (const node of queue) {
        for (const nxt of adj[node]) {
            if (!seen[nxt]) {
                seen[nxt] = true;
                parent[nxt] = node;
                queue.push(nxt);
            }
        }
    }

    let count = 0;
    for (let v = 0; v < n; v++) {
        // v is reachable when neither v nor any node above it is blocked.
        // path holds the nodes checked on this climb.
        let u = v;
        let clear = true;
        const path = [];
        while (u !== -1) {
            path.push(u);
            if (blocked.has(u)) {
                clear = false;
                break;
            }
            u = parent[u];
        }
        if (clear) count++;
    }
    return count;
}
