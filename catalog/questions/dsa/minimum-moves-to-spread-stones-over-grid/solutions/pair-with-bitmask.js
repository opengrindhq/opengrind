function minimumMoves(grid) {
    const spare = [];
    const empty = [];
    for (let r = 0; r < 3; r++) {
        for (let c = 0; c < 3; c++) {
            for (let extra = 1; extra < grid[r][c]; extra++) spare.push([r, c]);
            if (grid[r][c] === 0) empty.push([r, c]);
        }
    }
    const k = empty.length;
    const best = new Array(1 << k).fill(Infinity);
    best[0] = 0;
    for (let mask = 0; mask < (1 << k); mask++) {
        if (best[mask] === Infinity) continue;
        let placed = 0;
        for (let b = mask; b; b &= b - 1) placed++;
        if (placed >= spare.length) continue;
        const [sr, sc] = spare[placed];
        for (let j = 0; j < k; j++) {
            if (mask & (1 << j)) continue;
            const [er, ec] = empty[j];
            const cost = best[mask] + Math.abs(sr - er) + Math.abs(sc - ec);
            const next = mask | (1 << j);
            if (cost < best[next]) best[next] = cost;
        }
    }
    return best[(1 << k) - 1];
}
