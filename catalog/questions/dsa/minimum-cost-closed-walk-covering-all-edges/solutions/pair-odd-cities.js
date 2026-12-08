function minClosedWalk(n, roads) {
    const INF = Infinity;
    const d = Array.from({ length: n }, (_, i) => Array.from({ length: n }, (_, j) => (i === j ? 0 : INF)));
    const deg = new Array(n).fill(0);
    let total = 0;
    for (const [x, y, t] of roads) {
        const a = x - 1, b = y - 1;
        d[a][b] = Math.min(d[a][b], t);
        d[b][a] = d[a][b];
        deg[a]++;
        deg[b]++;
        total += t;
    }
    for (let k = 0; k < n; k++)
        for (let i = 0; i < n; i++)
            for (let j = 0; j < n; j++)
                d[i][j] = Math.min(d[i][j], d[i][k] + d[k][j]);
    for (let i = 0; i < n; i++) if (d[0][i] === INF) return -1;
    const odd = [];
    for (let i = 0; i < n; i++) if (deg[i] % 2 === 1) odd.push(i);
    const k = odd.length;
    if (k === 0) return total;
    const best = new Array(1 << k).fill(INF);
    best[0] = 0;
    for (let mask = 1; mask < (1 << k); mask++) {
        let bits = 0;
        for (let x = mask; x; x &= x - 1) bits++;
        if (bits % 2 === 1) continue;
        const i = 31 - Math.clz32(mask & -mask);
        const rest = mask ^ (1 << i);
        for (let j = i + 1; j < k; j++) {
            if ((rest >> j) & 1)
                best[mask] = Math.min(best[mask], best[rest ^ (1 << j)] + d[odd[i]][odd[j]]);
        }
    }
    return total + best[(1 << k) - 1];
}
