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
            let componentSize = 0n;
            const stack = [i];
            while (stack.length > 0) {
                const node = stack.pop();
                componentSize += 1n;
                const neighbors = adj[node];
                for (let j = 0; j < neighbors.length; j++) {
                    const neighbor = neighbors[j];
                    if (!visited[neighbor]) {
                        visited[neighbor] = 1;
                        stack.push(neighbor);
                    }
                }
            }
            remainingNodes -= componentSize;
            unreachablePairs += componentSize * remainingNodes;
        }
    }
    return Number(unreachablePairs);
}
