// Directions in clockwise order on the screen: down-right, down-left, up-left, up-right.
const DI = [1, 1, -1, -1];
const DJ = [1, -1, -1, 1];
// AFTER[v] is the value that must come right after v on a run.
const AFTER = [2, 2, 0];

// The cells of one leg: from (r, c) in one direction, for as long as the pattern holds.
function walk(grid, r, c, way) {
    const n = grid.length, m = grid[0].length, dr = DI[way], dc = DJ[way];
    const cells = [[r, c]];
    while (r + dr >= 0 && r + dr < n && c + dc >= 0 && c + dc < m && grid[r + dr][c + dc] === AFTER[grid[r][c]]) {
        r += dr;
        c += dc;
        cells.push([r, c]);
    }
    return cells;
}

function lenOfVDiagonal(grid) {
    let best = 0;
    for (let i = 0; i < grid.length; i++) {
        for (let j = 0; j < grid[0].length; j++) {
            if (grid[i][j] !== 1) continue;
            for (let k = 0; k < 4; k++) {
                const k2 = (k + 1) % 4;
                const first = walk(grid, i, j, k);
                // Turn after 1 cell, after 2 cells, and so on, up to the end of the first leg.
                for (let size = 1; size <= first.length; size++) {
                    const [row, col] = first[size - 1];
                    const after = walk(grid, row, col, k2).length - 1;
                    const total = size + after;
                    best = Math.max(best, total);
                }
            }
        }
    }
    return best;
}
