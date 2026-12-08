function finishOrder(n, pairs) {
    const adj = Array.from({length: n}, () => []);
    const indeg = new Array(n).fill(0);
    for (const [a, b] of pairs) {
        adj[a].push(b);
        indeg[b]++;
    }
    const free = [];
    for (let i = 0; i < n; i++) if (indeg[i] === 0) free.push(i);
    let forced = true;
    const order = [];
    while (free.length > 0) {
        if (free.length > 1) forced = false;
        const node = free.pop();
        order.push(node);
        for (const nxt of adj[node]) {
            if (--indeg[nxt] === 0) free.push(nxt);
        }
    }
    if (order.length < n) return [0, -1, -1];
    if (!forced) return [2, -1, -1];
    return [1, order[0], order[order.length - 1]];
}
