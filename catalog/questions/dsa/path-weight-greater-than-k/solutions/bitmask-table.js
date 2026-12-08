function hasLongPath(n, edges, s, k) {
    const weight = Array.from({ length: n }, () => Array(n).fill(-1));
    for (const [a, b, c] of edges) {
        weight[a][b] = c;
        weight[b][a] = c;
    }
    const full = 1 << n;
    const best = Array.from({ length: full }, () => Array(n).fill(-1));
    best[1 << s][s] = 0;
    let longest = 0;
    for (let mask = 0; mask < full; mask++) {
        for (let v = 0; v < n; v++) {
            const here = best[mask][v];
            if (here < 0) continue;
            longest = Math.max(longest, here);
            for (let u = 0; u < n; u++) {
                if (weight[v][u] < 0 || ((mask >> u) & 1)) continue;
                const nxt = mask | (1 << u);
                best[nxt][u] = Math.max(best[nxt][u], here + weight[v][u]);
            }
        }
    }
    return longest > k;
}
