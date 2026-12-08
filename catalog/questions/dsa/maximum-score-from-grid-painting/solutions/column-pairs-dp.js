function maximumScore(grid) {
    const n = grid.length;
    // prefix[c][r] is the sum of grid[0..r-1][c], the cells of column c above row r.
    const prefix = [];
    for (let c = 0; c < n; c++) {
        const sums = [0];
        for (let r = 0; r < n; r++) sums.push(sums[r] + grid[r][c]);
        prefix.push(sums);
    }
    const NEG = -Infinity;
    // best[b][a]: the best total so far, where column c is painted to height b and column c - 1 to height a.
    let best = Array.from({ length: n + 1 }, () => new Array(n + 1).fill(NEG));
    for (let b = 0; b <= n; b++) best[b][0] = 0;
    for (let c = 0; c < n; c++) {
        const pc = prefix[c];
        const nxt = Array.from({ length: n + 1 }, () => new Array(n + 1).fill(NEG));
        for (let b = 0; b <= n; b++) {
            const row = best[b];
            // Column c's white cells from row b up to max(a, d) score, with a the left height and d the right.
            const suffix = new Array(n + 2).fill(NEG);
            for (let a = n; a >= 0; a--) {
                let v = row[a];
                if (v > NEG) {
                    if (a > b) v += pc[a] - pc[b];
                    suffix[a] = Math.max(suffix[a + 1], v);
                } else {
                    suffix[a] = suffix[a + 1];
                }
            }
            let run = NEG;
            for (let d = 0; d <= n; d++) {
                if (row[d] > run) run = row[d];
                let value = NEG;
                if (run > NEG) value = run + (d > b ? pc[d] - pc[b] : 0);
                if (suffix[d + 1] > value) value = suffix[d + 1];
                nxt[d][b] = value;
            }
        }
        best = nxt;
    }
    // After the last column the current height must be 0, the empty column past the grid.
    let answer = 0;
    for (let a = 0; a <= n; a++) answer = Math.max(answer, best[0][a]);
    return answer;
}
