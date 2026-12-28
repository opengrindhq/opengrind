function weightedTreeQuerySum(n, edges, queries) {
    const adj = Array.from({ length: n }, () => []);
    for (const [u, v, w] of edges) {
        adj[u].push([v, w]);
        adj[v].push([u, w]);
    }
    const children = Array.from({ length: n }, () => []);
    const parent = new Array(n).fill(-1);
    const weight = new Array(n).fill(0);
    const depth = new Array(n).fill(0);
    const dist = new Array(n).fill(0);
    const stack = [0];
    while (stack.length > 0) {
        const u = stack.pop();
        for (const [v, w] of adj[u]) {
            if (v !== parent[u]) {
                parent[v] = u;
                weight[v] = w;
                depth[v] = depth[u] + 1;
                dist[v] = dist[u] + w;
                children[u].push(v);
                stack.push(v);
            }
        }
    }
    let total = 0;
    for (const [kind, x, y, w] of queries) {
        if (kind === 1) {
            const child = parent[x] === y ? x : y;
            const change = w - weight[child];
            weight[child] = w;
            const below = [child];
            for (const node of below) {
                dist[node] += change;
                for (const kid of children[node]) below.push(kid);
            }
        } else {
            let a = x;
            let b = y;
            while (a !== b) {
                if (depth[a] >= depth[b]) a = parent[a];
                else b = parent[b];
            }
            const meet = a;
            const answer = dist[x] + dist[y] - 2 * dist[meet];
            total += answer;
        }
    }
    return total;
}
