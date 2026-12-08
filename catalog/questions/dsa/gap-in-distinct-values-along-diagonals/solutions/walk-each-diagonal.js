function diagonalGap(grid) {
    const m = grid.length, n = grid[0].length;
    const answer = Array.from({length: m}, () => new Array(n).fill(0));
    const starts = [];
    for (let c = 0; c < n; c++) starts.push([0, c]);
    for (let r = 1; r < m; r++) starts.push([r, 0]);
    for (const [r0, c0] of starts) {
        const cells = [];
        for (let r = r0, c = c0; r < m && c < n; r++, c++) cells.push([r, c]);
        const len = cells.length;
        const above = new Array(len), below = new Array(len);
        let seen = new Set();
        for (let k = 0; k < len; k++) {
            const [r, c] = cells[k];
            above[k] = seen.size;
            seen.add(grid[r][c]);
        }
        seen = new Set();
        for (let k = len - 1; k >= 0; k--) {
            const [r, c] = cells[k];
            below[k] = seen.size;
            seen.add(grid[r][c]);
        }
        for (let k = 0; k < len; k++) {
            const [r, c] = cells[k];
            answer[r][c] = Math.abs(above[k] - below[k]);
        }
    }
    return answer;
}
