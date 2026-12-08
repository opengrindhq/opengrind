function minLines(points) {
    const n = points.length;
    const full = (1 << n) - 1;
    // through[i][j]: the set of points on the line through points i and j
    const through = Array.from({length: n}, () => new Array(n).fill(0));
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            for (let k = 0; k < n; k++) {
                const dx = points[j][0] - points[i][0], dy = points[j][1] - points[i][1];
                const ex = points[k][0] - points[i][0], ey = points[k][1] - points[i][1];
                if (dx * ey === dy * ex) through[i][j] |= 1 << k;
            }
        }
    }
    const INF = 1000000000;
    const best = new Array(full + 1).fill(INF);
    best[0] = 0;
    for (let mask = 0; mask < full; mask++) {
        if (best[mask] === INF) continue;
        let i = 0;
        while ((mask >> i) & 1) i++;
        for (let j = -1; j < n; j++) {
            if (j === i) continue;
            const cand = j < 0 ? (1 << i) : through[i][j];
            const nm = mask | cand;
            best[nm] = Math.min(best[nm], best[mask] + 1);
        }
    }
    return best[full];
}
