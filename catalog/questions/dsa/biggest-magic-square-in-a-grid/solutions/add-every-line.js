/**
 * @param {number[][]} grid
 * @return {number}
 */
function largestMagicSquare(grid) {
    const m = grid.length, n = grid[0].length;
    for (let side = Math.min(m, n); side >= 2; side--) {
        for (let top = 0; top + side <= m; top++) {
            for (let left = 0; left + side <= n; left++) {
                const rowTotals = new Array(side).fill(0);
                const colTotals = new Array(side).fill(0);
                const diagonals = [0, 0];
                for (let r = 0; r < side; r++) {
                    for (let c = 0; c < side; c++) {
                        const value = grid[top + r][left + c];
                        rowTotals[r] += value;
                        colTotals[c] += value;
                    }
                    diagonals[0] += grid[top + r][left + r];
                    diagonals[1] += grid[top + r][left + side - 1 - r];
                }
                const target = rowTotals[0];
                const ok = [...rowTotals, ...colTotals, ...diagonals].every((total) => total === target);
                if (ok) return side;
            }
        }
    }
    return 1;
}
