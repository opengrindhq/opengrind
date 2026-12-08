function longestPathAfterOneOperation(firstEdges, secondEdges) {
    return treeDiameter(firstEdges) + treeDiameter(secondEdges) + 1;
}

function treeDiameter(edges) {
    const n = edges.length + 1;
    const adj = Array.from({length: n}, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    const end = farthest(adj, 0)[0];
    return farthest(adj, end)[1];
}

function farthest(adj, start) {
    const dist = new Array(adj.length).fill(-1);
    dist[start] = 0;
    const stack = [start];
    let far = start;
    while (stack.length > 0) {
        const u = stack.pop();
        for (const v of adj[u]) {
            if (dist[v] < 0) {
                dist[v] = dist[u] + 1;
                stack.push(v);
                if (dist[v] > dist[far]) far = v;
            }
        }
    }
    return [far, dist[far]];
}
