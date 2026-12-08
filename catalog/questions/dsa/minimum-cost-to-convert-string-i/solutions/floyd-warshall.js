function minimumCost(source, target, original, changed, cost) {
    const INF = Number.MAX_SAFE_INTEGER;
    // dist[a][b] is the cheapest way to turn letter a into letter b, through any chain of changes.
    const dist = Array.from({ length: 26 }, (_, i) => Array.from({ length: 26 }, (_, j) => (i === j ? 0 : INF)));
    for (let i = 0; i < original.length; i++) {
        const a = original[i].charCodeAt(0) - 97, b = changed[i].charCodeAt(0) - 97;
        dist[a][b] = Math.min(dist[a][b], cost[i]);
    }
    for (let k = 0; k < 26; k++)
        for (let i = 0; i < 26; i++)
            for (let j = 0; j < 26; j++)
                if (dist[i][k] + dist[k][j] < dist[i][j]) dist[i][j] = dist[i][k] + dist[k][j];
    let total = 0;
    for (let i = 0; i < source.length; i++) {
        const d = dist[source.charCodeAt(i) - 97][target.charCodeAt(i) - 97];
        if (d >= INF) return -1;
        total += d;
    }
    return total;
}
