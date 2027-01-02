function diagonalGap(grid) {
    const m = grid.length, n = grid[0].length;
    const answer = Array.from({length: m}, () => new Array(n).fill(0));
    const starts = [];
    for (let c = 0; c < n; c++) starts.push([0, c]);
    for (let r = 1; r < m; r++) starts.push([r, 0]);
    for (const [r0, c0] of starts) {
        const cells = [], values = [];
        for (let r = r0, c = c0; r < m && c < n; r++, c++) {
            cells.push([r, c]);
            values.push(grid[r][c]);
        }
        const size = values.length;

        // above[k]: how many distinct values come before cell k on this diagonal.
        const above = new Array(size).fill(0);
        let seen = new Set();
        for (let k = 0; k < size; k++) {
            above[k] = seen.size;
            seen.add(values[k]);
        }

        // below[k]: how many distinct values come after it. Start again with nothing seen.
        const below = new Array(size).fill(0);
        seen = new Set();
        for (let j = size - 1; j >= 0; j--) {
            below[j] = seen.size;
            seen.add(values[j]);
        }

        for (let i = 0; i < size; i++) {
            const [r, c] = cells[i];
            answer[r][c] = Math.abs(above[i] - below[i]);
        }
    }
    return answer;
}
