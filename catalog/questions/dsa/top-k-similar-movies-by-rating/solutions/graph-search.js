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
    const ranked = [...found].sort((a, b) => ratings[a] !== ratings[b] ? ratings[b] - ratings[a] : a - b);
    const best = ranked.slice(0, k);
    return best;
}
