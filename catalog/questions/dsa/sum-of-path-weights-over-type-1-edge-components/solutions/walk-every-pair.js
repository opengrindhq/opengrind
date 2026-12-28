function sumGoodPaths(n, edges) {
    const MOD = 1000000007;
    const adj = Array.from({length: n + 1}, () => []);
    for (const [u, v, kind, w] of edges) {
        if (kind === 1) {
            adj[u].push([v, w]);
            adj[v].push([u, w]);
        }
    }
    let total = 0;
    for (let s = 1; s <= n; s++) {
        const dist = new Array(n + 1).fill(-1);  // -1: not reached by type 1 edges
        dist[s] = 0;
        const stack = [s];
        while (stack.length > 0) {
            const x = stack.pop();
            for (const [y, w] of adj[x]) {
                if (dist[y] < 0) {
                    dist[y] = dist[x] + w;
                    stack.push(y);
                }
            }
        }
        let added = 0;
        for (let t = s + 1; t <= n; t++) {  // only larger numbers, so each pair counts once
            if (dist[t] >= 0) added += dist[t];
        }
        total = (total + added) % MOD;  // a raw total can pass what a JavaScript number holds exactly
    }
    return total;
}
