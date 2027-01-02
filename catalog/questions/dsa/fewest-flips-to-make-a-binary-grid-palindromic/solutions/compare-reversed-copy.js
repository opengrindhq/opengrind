function minFlips(grid) {
    const m = grid.length, n = grid[0].length;
    let row_flips = 0;
    for (let r = 0; r < m; r++) {
        const row = grid[r];
        const row_copy = row.slice().reverse();
        const row_differ = [];
        for (let i = 0; i < n; i++)
            if (row[i] !== row_copy[i]) row_differ.push(i);
        row_flips += row_differ.length / 2;  // each wrong pair shows up at both of its places
    }
    let col_flips = 0;
    for (let c = 0; c < n; c++) {
        const col = grid.map((row) => row[c]);
        const col_copy = col.slice().reverse();
        const col_differ = [];
        for (let i = 0; i < m; i++)
            if (col[i] !== col_copy[i]) col_differ.push(i);
        col_flips += col_differ.length / 2;
    }
    return Math.min(row_flips, col_flips);
}
