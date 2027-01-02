function minimumWeight(n, edges, src1, src2, dest) {
    const settle = (start, backwards) => {
        const dist = new Array(n).fill(Infinity);
        dist[start] = 0;
        let changed = true;
        while (changed) {
            changed = false;
            for (const [a, b, w] of edges) {
                const u = backwards ? b : a;
                const v = backwards ? a : b;
                if (dist[u] + w < dist[v]) {
                    dist[v] = dist[u] + w;
                    changed = true;
                }
            }
        }
        return dist;
    };

    const fromSrc1 = settle(src1, false);
    const fromSrc2 = settle(src2, false);
    const toDest = settle(dest, true);
    let best = Infinity;
    for (let v = 0; v < n; v++) {
        const total = fromSrc1[v] + fromSrc2[v] + toDest[v];
        best = Math.min(best, total);
    }
    return best < Infinity ? best : -1;
}
