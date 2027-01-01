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
    for (let start = 0; start < n; start++) {
        if (gone[start] || seen[start]) continue;
        seen[start] = true;
        const stack = [start], group = [];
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
