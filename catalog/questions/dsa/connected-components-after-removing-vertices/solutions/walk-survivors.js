function componentsAfterRemoval(n, edges, invaders) {
    const gone = new Array(n).fill(false);
    for (const v of invaders) gone[v] = true;
    const adj = Array.from({length: n}, () => []);
    for (const [u, v] of edges) {
        if (!gone[u] && !gone[v]) {
            adj[u].push(v);
            adj[v].push(u);
        }
    }
    const seen = new Array(n).fill(false);
    const result = [];
    for (let s = 0; s < n; s++) {
        if (gone[s] || seen[s]) continue;
        seen[s] = true;
        const stack = [s], group = [];
        while (stack.length > 0) {
            const x = stack.pop();
            group.push(x);
            for (const y of adj[x]) {
                if (!seen[y]) {
                    seen[y] = true;
                    stack.push(y);
                }
            }
        }
        group.sort((a, b) => a - b);
        result.push(group);
    }
    return result;
}
