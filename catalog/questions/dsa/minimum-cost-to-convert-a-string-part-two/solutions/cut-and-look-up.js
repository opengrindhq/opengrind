function minimumCost(source, target, original, changed, cost) {
    const INF = Infinity;
    // Number every rule text.
    const ids = new Map();
    for (const text of original.concat(changed)) if (!ids.has(text)) ids.set(text, ids.size);
    const m = ids.size;

    // dist[a][b] is the cheapest chain of rules that turns text a into text b.
    const dist = Array.from({ length: m }, () => new Array(m).fill(INF));
    for (let a = 0; a < m; a++) dist[a][a] = 0;
    for (let r = 0; r < original.length; r++) {
        const a = ids.get(original[r]), b = ids.get(changed[r]);
        dist[a][b] = Math.min(dist[a][b], cost[r]);
    }
    for (let k = 0; k < m; k++)
        for (let i = 0; i < m; i++)
            if (dist[i][k] < INF)
                for (let j = 0; j < m; j++)
                    if (dist[i][k] + dist[k][j] < dist[i][j]) dist[i][j] = dist[i][k] + dist[k][j];

    // best[p] is the least cost to put the first p letters right.
    const n = source.length;
    const lengths = [...new Set(original.map((text) => text.length))].sort((x, y) => x - y);
    const best = new Array(n + 1).fill(INF);
    best[0] = 0;
    for (let start = 0; start < n; start++) {
        if (best[start] === INF) continue;
        if (source[start] === target[start]) best[start + 1] = Math.min(best[start + 1], best[start]);
        for (const length of lengths) {
            const stop = start + length;
            if (stop > n) break;
            const have = ids.get(source.slice(start, stop)), want = ids.get(target.slice(start, stop));
            if (have === undefined || want === undefined) continue;
            best[stop] = Math.min(best[stop], best[start] + dist[have][want]);
        }
    }
    return best[n] === INF ? -1 : best[n];
}
