function validTree(n, edges) {
    if (edges.length !== n - 1) {
        return false;
    }
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    for (let start = 0; start < n; start++) {
        const seen = new Set([start]);
        const stack = [start];
        let count = 1;
        while (stack.length > 0) {
            const u = stack.pop();
            for (const v of adj[u]) {
                if (!seen.has(v)) {
                    seen.add(v);
                    count++;
                    stack.push(v);
                }
            }
        }
        if (count !== n) {
            return false;
        }
    }
    return true;
}
