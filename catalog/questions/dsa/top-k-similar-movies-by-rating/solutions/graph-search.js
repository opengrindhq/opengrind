function topKSimilar(ratings, edges, target, k) {
    const n = ratings.length;
    const adj = Array.from({length: n}, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    const seen = new Array(n).fill(false);
    seen[target] = true;
    const todo = [target];
    const found = [];
    while (todo.length > 0) {
        const u = todo.pop();
        for (const v of adj[u]) {
            if (!seen[v]) {
                seen[v] = true;
                found.push(v);
                todo.push(v);
            }
        }
    }
    found.sort((a, b) => ratings[a] !== ratings[b] ? ratings[b] - ratings[a] : a - b);
    return found.slice(0, k);
}
