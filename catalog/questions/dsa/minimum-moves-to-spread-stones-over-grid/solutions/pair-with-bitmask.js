function minimumMoves(grid) {
    const spare = [];  // one entry per extra stone, at the cell it sits in
    const empty = [];  // cells with no stone
    for (let r = 0; r < 3; r++) {
        for (let c = 0; c < 3; c++) {
            for (let extra = 1; extra < grid[r][c]; extra++) spare.push([r, c]);
            if (grid[r][c] === 0) empty.push([r, c]);
        }
    }
    const k = empty.length;
    // best[mask]: fewest moves to fill exactly the empty cells in mask, using the first few spare stones.
    const best = new Array(1 << k).fill(Infinity);
    best[0] = 0;
    for (let mask = 0; mask < (1 << k); mask++) {
        if (best[mask] === Infinity) continue;
        let i = 0;  // the next spare stone to place: one for each bit set in mask
        for (let b = mask; b; b &= b - 1) i++;
        if (i >= spare.length) continue;
        const [sr, sc] = spare[i];
        for (let j = 0; j < k; j++) {
            if (!((mask >> j) & 1)) {
                const [er, ec] = empty[j];
                const nxt = mask | (1 << j);
                const moves = Math.abs(sr - er) + Math.abs(sc - ec);
                const total = best[mask] + moves;
                const held = best[nxt];
                const kept = Math.min(held, total);
                best[nxt] = kept;
            }
        }
    }
    return best[(1 << k) - 1];
}
