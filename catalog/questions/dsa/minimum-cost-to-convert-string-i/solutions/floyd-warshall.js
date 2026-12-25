function minimumCost(source, target, original, changed, cost) {
    const INF = Infinity;
    // dist[i][j] is the cheapest way known to turn letter i into letter j. A letter stays itself for free.
    const dist = Array.from({ length: 26 }, (_, i) => Array.from({ length: 26 }, (_, j) => (i === j ? 0 : INF)));
    for (let c = 0; c < original.length; c++) {
        const a = original[c].charCodeAt(0) - 97, b = changed[c].charCodeAt(0) - 97;
        dist[a][b] = Math.min(dist[a][b], cost[c]);
    }
    // Each letter k gets a turn as a stop: every pair i, j may now go i to k, then k to j.
    for (let k = 0; k < 26; k++)
        for (let i = 0; i < 26; i++)
            for (let j = 0; j < 26; j++) dist[i][j] = Math.min(dist[i][j], dist[i][k] + dist[k][j]);
    let total = 0;
    for (let p = 0; p < source.length; p++) {
        const a = source.charCodeAt(p) - 97, b = target.charCodeAt(p) - 97;
        const price = dist[a][b];
        if (price === INF) return -1;
        total += price;
    }
    return total;
}
