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
    // Both cuts run the same way: three strips.
    for (let a = 1; a < rows; a++) {
        for (let b = a + 1; b < rows; b++) {
            const first = box(0, a, 0, cols);
            const second = box(a, b, 0, cols);
            const third = box(b, rows, 0, cols);
            const rowStrips = first + second + third;
            best = Math.min(best, rowStrips);
        }
    }
    for (let i = 1; i < cols; i++) {
        for (let j = i + 1; j < cols; j++) {
            const leftPart = box(0, rows, 0, i);
            const midPart = box(0, rows, i, j);
            const rightPart = box(0, rows, j, cols);
            const columnStrips = leftPart + midPart + rightPart;
            best = Math.min(best, columnStrips);
        }
    }
    // One straight cut, and one side of it cut again the other way: a whole side and two quarters.
    for (let r = 1; r < rows; r++) {
        const top = box(0, r, 0, cols), bottom = box(r, rows, 0, cols);
        for (let c = 1; c < cols; c++) {
            const topLeft = box(0, r, 0, c), topRight = box(0, r, c, cols);
            const bottomLeft = box(r, rows, 0, c), bottomRight = box(r, rows, c, cols);
            const left = box(0, rows, 0, c), right = box(0, rows, c, cols);
            const keepTop = top + bottomLeft + bottomRight;
            const keepBottom = bottom + topLeft + topRight;
            const keepLeft = left + topRight + bottomRight;
            const keepRight = right + topLeft + bottomLeft;
            best = Math.min(best, keepTop, keepBottom, keepLeft, keepRight);
        }
    }
    return best;
}
