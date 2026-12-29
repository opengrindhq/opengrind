function minLines(points) {
    const n = points.length;
    const full = (1 << n) - 1;
    // through[i][j]: every point on the line through points i and j, one bit for each point
    const through = Array.from({length: n}, () => new Array(n).fill(0));
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            const [x1, y1] = points[i], [x2, y2] = points[j];
            for (let k = 0; k < n; k++) {
                const [x, y] = points[k];
                if ((x2 - x1) * (y - y1) === (y2 - y1) * (x - x1)) through[i][j] |= 1 << k;
            }
        }
    }
    const INF = 1000000000;
    // best[mask]: fewest lines whose covered points are exactly mask
    const best = new Array(full + 1).fill(INF);
    best[0] = 0;
    let answer = best[full];
    for (let mask = 0; mask < full; mask++) {
        if (best[mask] === INF) continue;
        let first = 0;
        while ((mask >> first) & 1) first++;
        const used = best[mask] + 1;
        // Some line must cover point first: one through it alone, or one through it and another point.
        for (let j = 0; j < n; j++) {
            const line = j === first ? 1 << first : through[first][j];
            const reached = mask | line;
            best[reached] = Math.min(best[reached], used);
        }
        answer = best[full];
    }
    return answer;
}
