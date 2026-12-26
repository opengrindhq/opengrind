function countPairs(n, edges) {
    const adj = Array.from({ length: n }, () => []);
    for (let i = 0; i < edges.length; i++) {
        const u = edges[i][0];
        const v = edges[i][1];
        adj[u].push(v);
        adj[v].push(u);
    }

    const visited = new Uint8Array(n);
    let unreachablePairs = 0n;
    let remainingNodes = BigInt(n);

    for (let i = 0; i < n; i++) {
        if (!visited[i]) {
            visited[i] = 1;
            const group = [];
            const stack = [i];
            while (stack.length > 0) {
                const node = stack.pop();
                group.push(node);
                const neighbors = adj[node];
                for (let j = 0; j < neighbors.length; j++) {
                    const neighbor = neighbors[j];
                    if (!visited[neighbor]) {
                        visited[neighbor] = 1;
                        stack.push(neighbor);
                    }
                }
            }
            const componentSize = BigInt(group.length);
            remainingNodes -= componentSize;
            // Pairs with groups found earlier were counted then, so multiply by the nodes still left.
            const newPairs = componentSize * remainingNodes;
            unreachablePairs += newPairs;
        }
    }
    return Number(unreachablePairs);
}
