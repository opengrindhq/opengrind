function minimumVertexCover(n, edges) {
    const adj = new Array(n).fill(0);
    for (const [a, b] of edges) {
        adj[a - 1] |= 1 << (b - 1);
        adj[b - 1] |= 1 << (a - 1);
    }
    const popcount = (x) => {
        let c = 0;
        while (x) { x &= x - 1; c++; }
        return c;
    };
    const solve = (mask) => {
        let bestV = -1, bestD = 0;
        for (let v = 0; v < n; v++) {
            if (!((mask >> v) & 1)) continue;
            const nb = adj[v] & mask;
            const d = popcount(nb);
            if (d === 1) return 1 + solve(mask & ~nb);
            if (d > bestD) { bestD = d; bestV = v; }
        }
        if (bestD === 0) return 0;
        const nb = adj[bestV] & mask;
        const takeV = 1 + solve(mask & ~(1 << bestV));
        const takeN = popcount(nb) + solve(mask & ~nb & ~(1 << bestV));
        return Math.min(takeV, takeN);
    };
    return solve((1 << n) - 1);
}
