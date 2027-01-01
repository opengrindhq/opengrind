function placedCoins(edges, cost) {
    const n = cost.length;
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    // Walk from the root: a node's children are its neighbours without its parent.
    const children = adj;
    const todo = [0];
    while (todo.length) {
        const v = todo.pop();
        for (const w of children[v]) {
            children[w] = children[w].filter((x) => x !== v);
            todo.push(w);
        }
    }
    const coins = [];
    for (let v = 0; v < n; v++) {
        const subtree = [v];
        // The list grows as it is read, until nothing is left below.
        for (let at = 0; at < subtree.length; at++) {
            for (const w of children[subtree[at]]) subtree.push(w);
        }
        const ranked = [...subtree].sort((a, b) => cost[a] - cost[b]);
        let best = 1;
        if (ranked.length >= 3) {
            const low = ranked.slice(0, 2);
            const top = ranked.slice(-3);
            const [third, second, largest] = top.map((x) => cost[x]);
            const [smallest, nextSmallest] = low.map((x) => cost[x]);
            const productTop = largest * second * third;
            const productMixed = largest * smallest * nextSmallest;
            const triple = productTop >= productMixed ? top : [low[0], low[1], top[2]];
            best = Math.max(0, cost[triple[0]] * cost[triple[1]] * cost[triple[2]]);
        }
        coins.push(best);
    }
    return coins;
}
