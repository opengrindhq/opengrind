function splitBest(ending, starting) {
    const lines = ending.length;
    // before[cut]: the largest square inside the first `cut` lines.
    const before = new Array(lines + 1).fill(0);
    for (let line = 1; line <= lines; line++) {
        before[line] = Math.max(before[line - 1], ...ending[line - 1]);
    }
    // after[cut]: the largest square inside the other lines.
    const after = new Array(lines + 1).fill(0);
    for (let line = lines - 1; line >= 0; line--) {
        after[line] = Math.max(after[line + 1], ...starting[line]);
    }
    let best = 0;
    for (let cut = 1; cut < lines; cut++) {
        const sideBefore = before[cut];
        const sideAfter = after[cut];
        const pair = Math.min(sideBefore, sideAfter);
        best = Math.max(best, pair);
    }
    return best;
}

function transpose(table) {
    return table[0].map((_, c) => table.map(row => row[c]));
}

function largestSquarePair(grid) {
    const rows = grid.length, cols = grid[0].length;
    // ends[r][c]: side of the largest usable square whose bottom-right cell is (r, c).
    const ends = Array.from({length: rows}, () => new Array(cols).fill(0));
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (grid[r][c]) {
                let smallest = 0;
                if (r > 0 && c > 0) {
                    const up = ends[r - 1][c];
                    const left = ends[r][c - 1];
                    const upLeft = ends[r - 1][c - 1];
                    smallest = Math.min(up, left, upLeft);
                }
                ends[r][c] = smallest + 1;
            }
        }
    }
    // starts[i][j]: the same, for the square whose top-left cell is (i, j).
    const starts = Array.from({length: rows}, () => new Array(cols).fill(0));
    for (let i = rows - 1; i >= 0; i--) {
        for (let j = cols - 1; j >= 0; j--) {
            if (grid[i][j]) {
                starts[i][j] = 1;
                if (i + 1 < rows && j + 1 < cols) {
                    starts[i][j] += Math.min(starts[i + 1][j], starts[i][j + 1], starts[i + 1][j + 1]);
                }
            }
        }
    }
    const byRows = splitBest(ends, starts);
    const byCols = splitBest(transpose(ends), transpose(starts));
    return Math.max(byRows, byCols);
}
