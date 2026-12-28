function canSplitEqual(adj, k) {
    const n = adj.length;
    if (n % k !== 0) return false;
    const need = n / k;
    // List the edges outward from node 0, so a is always joined to node 0 before b.
    const walk = [[-1, 0]];
    for (const [came, a] of walk) {
        for (const b of adj[a]) {
            if (b !== came) walk.push([a, b]);
        }
    }
    const edges = walk.slice(1);
    // k pieces take k - 1 cuts, so try every set of k - 1 edges.
    const m = k - 1;
    const total = edges.length;
    const chosen = Array.from({ length: m }, (_, i) => i);
    while (true) {
        const cut = new Array(total).fill(false);
        for (const i of chosen) cut[i] = true;
        // A piece is named by its node nearest to node 0.
        const top = new Array(n).fill(0);
        edges.forEach(([a, b], i) => {
            top[b] = cut[i] ? b : top[a];
        });
        const size = new Array(n).fill(0);
        for (const t of top) size[t]++;
        const good = top.every((t) => size[t] === need);
        if (good) return true;
        // Move on to the next set of m edges.
        let i = m - 1;
        while (i >= 0 && chosen[i] === total - m + i) i--;
        if (i < 0) return false;
        chosen[i]++;
        for (let j = i + 1; j < m; j++) chosen[j] = chosen[j - 1] + 1;
    }
}
