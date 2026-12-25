function findPath(n, edges, start, target) {
    const adj = Array.from({length: n}, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    const visited = new Array(n).fill(false);
    visited[start] = true;
    // Each entry: a vertex on the route, and how many of its neighbours have been tried.
    const route = [[start, 0]];
    while (route.length > 0) {
        const top = route[route.length - 1];
        const v = top[0];
        if (v === target) {
            return route.map(f => f[0]).reverse();
        }
        const tried = top[1];
        if (tried < adj[v].length) {
            const w = adj[v][tried];
            top[1]++;
            if (!visited[w]) {
                visited[w] = true;
                route.push([w, 0]);
            }
        } else {
            route.pop();
        }
    }
    return [];
}
