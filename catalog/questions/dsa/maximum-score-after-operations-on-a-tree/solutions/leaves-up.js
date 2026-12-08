function maximumScoreAfterOperations(edges, values) {
    const n = values.length;
    const adj = Array.from({length: n}, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    // Breadth-first order from the root: every node comes before its children.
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
    const childSum = new Array(n).fill(0), childCount = new Array(n).fill(0), keep = new Array(n).fill(0);
    let total = 0;
    for (const v of values) total += v;
    for (let i = n - 1; i >= 0; i--) {
        const v = order[i];
        keep[v] = childCount[v] === 0 ? values[v] : Math.min(values[v], childSum[v]);
        if (v !== 0) {
            childSum[parent[v]] += keep[v];
            childCount[parent[v]] += 1;
        }
    }
    return total - keep[0];
}
