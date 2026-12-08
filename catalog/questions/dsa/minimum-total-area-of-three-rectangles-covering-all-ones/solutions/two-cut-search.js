/**
 * @param {number[][]} grid
 * @return {number}
 */
function minimumSum(grid) {
    const rows = grid.length, cols = grid[0].length;
    const rowp = [], colp = [];
    for (let r = 0; r < rows; r++) {
        rowp.push(new Array(cols + 1).fill(0));
        for (let c = 0; c < cols; c++) rowp[r][c + 1] = rowp[r][c] + grid[r][c];
    }
    for (let c = 0; c < cols; c++) {
        colp.push(new Array(rows + 1).fill(0));
        for (let r = 0; r < rows; r++) colp[c][r + 1] = colp[c][r] + grid[r][c];
    }

    // Area of the smallest rectangle holding every 1 in rows r1..r2-1 and columns c1..c2-1; 0 if none.
    const box = (r1, r2, c1, c2) => {
        let top = -1, bottom = -1, left = -1, right = -1;
        for (let r = r1; r < r2; r++) {
            if (rowp[r][c2] - rowp[r][c1] > 0) {
                if (top < 0) top = r;
                bottom = r;
            }
        }
        if (top < 0) return 0;
        for (let c = c1; c < c2; c++) {
            if (colp[c][r2] - colp[c][r1] > 0) {
                if (left < 0) left = c;
                right = c;
            }
        }
        return (bottom - top + 1) * (right - left + 1);
    };

    let best = 3 * rows * cols;
    for (let a = 1; a < rows; a++) {
        for (let b = a + 1; b < rows; b++) {
            best = Math.min(best, box(0, a, 0, cols) + box(a, b, 0, cols) + box(b, rows, 0, cols));
        }
    }
    for (let a = 1; a < cols; a++) {
        for (let b = a + 1; b < cols; b++) {
            best = Math.min(best, box(0, rows, 0, a) + box(0, rows, a, b) + box(0, rows, b, cols));
        }
    }
    for (let r = 1; r < rows; r++) {
        for (let c = 1; c < cols; c++) {
            best = Math.min(best, box(0, r, 0, cols) + box(r, rows, 0, c) + box(r, rows, c, cols));
            best = Math.min(best, box(r, rows, 0, cols) + box(0, r, 0, c) + box(0, r, c, cols));
            best = Math.min(best, box(0, rows, 0, c) + box(0, r, c, cols) + box(r, rows, c, cols));
            best = Math.min(best, box(0, rows, c, cols) + box(0, r, 0, c) + box(r, rows, 0, c));
        }
    }
    return best;
}
