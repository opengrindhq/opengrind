function hasLongPath(n, edges, s, k) {
    const weight = Array.from({ length: n }, () => Array(n).fill(-1));
    for (const [a, b, c] of edges) {
        weight[a][b] = c;
        weight[b][a] = c;
    }
    const onPath = Array(n).fill(false);

    // The path stands at v and is `total` long. A vertex is marked while the path uses it, then freed.
    function walk(v, total) {
        if (total > k) return true;
        onPath[v] = true;
        for (let u = 0; u < n; u++) {
            if (weight[v][u] < 0 || onPath[u]) continue;
            const length = weight[v][u];
            if (walk(u, total + length)) return true;
        }
        onPath[v] = false;
        return false;
    }

    return walk(s, 0);
}
