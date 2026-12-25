function countPairs(n, edges) {
    const adj = Array.from({ length: n }, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }

    let unreachable = 0;
    for (let start = 0; start < n; start++) {
        const visited = new Uint8Array(n);
        visited[start] = 1;
        const stack = [start];
        let reachable = 0;
        while (stack.length > 0) {
            const node = stack.pop();
            reachable++;
            for (const neighbor of adj[node]) {
                if (!visited[neighbor]) {
                    visited[neighbor] = 1;
                    stack.push(neighbor);
                }
            }
        }
        const missed = n - reachable;
        unreachable += missed;
    }

    // Each pair was missed twice, once from each of its nodes.
    return unreachable / 2;
}
