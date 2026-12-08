function shortestPathLength(graph) {
    const n = graph.length;
    const full = (1 << n) - 1;
    // A state is (node we stand on, set of nodes touched so far). Each edge costs one step.
    const seen = Array.from({ length: n }, () => new Array(1 << n).fill(false));
    const queue = [];
    let head = 0;
    for (let v = 0; v < n; v++) {
        seen[v][1 << v] = true;
        queue.push([v, 1 << v, 0]);
    }
    while (head < queue.length) {
        const [node, visited, steps] = queue[head++];
        if (visited === full) return steps;
        for (const nxt of graph[node]) {
            const nextVisited = visited | (1 << nxt);
            if (!seen[nxt][nextVisited]) {
                seen[nxt][nextVisited] = true;
                queue.push([nxt, nextVisited, steps + 1]);
            }
        }
    }
    return -1;
}
