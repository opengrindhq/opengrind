function maximumScore(grid) {
    const n = grid.length;
    const NEG = -Infinity;
    // best[b][a]: the best total so far, where column c is painted to height b and column c - 1 to height a.
    // Columns before c - 1 are already scored. Heights run from 0 (nothing painted) to n (all painted).
    let best = Array.from({ length: n + 1 }, () => [0, ...new Array(n).fill(NEG)]);
    for (let c = 0; c < n; c++) {
        // prefix[r] is the sum of grid[0..r-1][c], the cells of column c above row r.
        const prefix = [0];
        for (let r = 0; r < n; r++) prefix.push(prefix[r] + grid[r][c]);
        const nxt = Array.from({ length: n + 1 }, () => new Array(n + 1).fill(0));
        for (let b = 0; b <= n; b++) {
            const row = best[b];
            // gain[h]: what column c scores when its taller neighbour has height h, its white cells from row b to h - 1.
            const gain = prefix.map((total) => Math.max(0, total - prefix[b]));
            // shorter[d]: the best total before column c over left heights a <= d. The right height d decides the gain.
            const shorter = row.slice();
            for (let d = 1; d <= n; d++) shorter[d] = Math.max(shorter[d - 1], row[d]);
            // taller[d + 1]: the best total with column c, over left heights a > d. The left height decides the gain.
            const taller = new Array(n + 2).fill(NEG);
            for (let a = n; a >= 0; a--) taller[a] = Math.max(taller[a + 1], row[a] + gain[a]);
            for (let d = 0; d <= n; d++) nxt[d][b] = Math.max(shorter[d] + gain[d], taller[d + 1]);
        }
        best = nxt;
    }
    // The empty column past the grid can't be painted, so only next height 0 counts.
    return Math.max(...best[0]);
}
