function minTime(n, edges, hasApple) {
    const adj = Array.from({length: n}, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    // Breadth-first order from vertex 0: every vertex comes after its parent.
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
    // needed[v] is true when v or something beyond it holds an apple.
    const needed = hasApple.slice();
    let total = 0;
    for (let i = order.length - 1; i >= 0; i--) {
        const v = order[i];
        const p = parent[v];
        if (v !== 0 && needed[v]) {
            total += 2;
            needed[p] = true;
        }
    }
    return total;
}
