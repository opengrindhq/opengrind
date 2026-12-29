function minClosedWalk(n, roads) {
    const INF = Infinity;
    const dist = Array.from({ length: n }, (_, i) => Array.from({ length: n }, (_, j) => (i === j ? 0 : INF)));
    const count = new Array(n).fill(0); // roads at each city
    let total = 0;
    for (const [x, y, t] of roads) {
        const a = x - 1, b = y - 1;
        dist[a][b] = dist[b][a] = Math.min(dist[a][b], t);
        count[a]++;
        count[b]++;
        total += t;
    }

    // Cheapest routes: let each city take a turn as a stop on the way.
    for (let mid = 0; mid < n; mid++)
        for (let i = 0; i < n; i++)
            for (let j = 0; j < n; j++)
                dist[i][j] = Math.min(dist[i][j], dist[i][mid] + dist[mid][j]);
    if (dist[0].includes(INF)) return -1;

    const odd = [];
    for (let i = 0; i < n; i++) if (count[i] % 2 === 1) odd.push(i);
    const k = odd.length;
    const bitCount = (x) => {
        let bits = 0;
        for (; x; x &= x - 1) bits++;
        return bits;
    };
    // best[group] is the least extra time that pairs up the odd cities whose bits are set in group.
    const best = new Array(1 << k).fill(INF);
    best[0] = 0;
    for (let group = 1; group < 1 << k; group++) {
        if (bitCount(group) % 2 === 1) continue;
        const p = 31 - Math.clz32(group & -group); // the lowest city in the group
        const first = odd[p];
        for (let q = p + 1; q < k; q++) {
            if ((group >> q) & 1) {
                const partner = odd[q];
                const others = group ^ (1 << p) ^ (1 << q);
                const cost = dist[first][partner] + best[others];
                best[group] = Math.min(best[group], cost);
            }
        }
    }
    const extra = best[(1 << k) - 1];
    return total + extra;
}
