function maxGold(mine) {
    const n = mine.length, m = mine[0].length;
    let best = mine.map(row => row[0]);
    for (let c = 1; c < m; c++) {
        const before = best;
        best = new Array(n);
        for (let r = 0; r < n; r++) {
            const up = r - 1, down = r + 1;
            let largest = before[r];
            if (up >= 0) largest = Math.max(largest, before[up]);
            if (down < n) largest = Math.max(largest, before[down]);
            best[r] = largest + mine[r][c];
        }
    }
    return Math.max(...best);
}
