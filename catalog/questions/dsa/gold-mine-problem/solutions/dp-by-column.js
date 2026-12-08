function maxGold(mine) {
    const n = mine.length, m = mine[0].length;
    let best = mine.map(row => row[0]);
    for (let c = 1; c < m; c++) {
        const next = new Array(n);
        for (let r = 0; r < n; r++) {
            let prev = best[r];
            if (r > 0) prev = Math.max(prev, best[r - 1]);
            if (r + 1 < n) prev = Math.max(prev, best[r + 1]);
            next[r] = prev + mine[r][c];
        }
        best = next;
    }
    return Math.max(...best);
}
