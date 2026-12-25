function minTime(n, edges, hasApple) {
    const adj = Array.from({length: n}, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    // Parent of every vertex when the tree is rooted at 0.
    const parent = new Array(n).fill(-1);
    const seen = new Array(n).fill(false);
    const order = [0];
    seen[0] = true;
    for (let i = 0; i < order.length; i++) {
        const v = order[i];
        for (const w of adj[v]) {
            if (!seen[w]) {
                seen[w] = true;
                parent[w] = v;
                order.push(w);
            }
        }
    }
    // paid holds the lower end of every edge that must be walked. The start is never in it.
    const paid = new Set();
    for (let v = 0; v < n; v++) {
        if (hasApple[v]) {
            let u = v;
            while (u !== 0) {
                const child = u;
                u = parent[child];
                paid.add(child);
            }
        }
    }
    const seconds = 2 * paid.size;
    return seconds;
}
