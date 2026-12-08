/**
 * @param {number[][]} fruits
 * @return {number}
 */
function maxCollectedFruits(fruits) {
    const n = fruits.length;
    let total = 0;
    for (let i = 0; i < n; i++) total += fruits[i][i];
    total += bestAboveDiagonal(fruits);
    const transposed = Array.from({ length: n }, () => new Array(n).fill(0));
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) transposed[j][i] = fruits[i][j];
    }
    total += bestAboveDiagonal(transposed);
    return total;
}

function bestAboveDiagonal(grid) {
    const n = grid.length;
    const unreachable = -1;
    let best = new Array(n).fill(unreachable);
    best[n - 1] = grid[0][n - 1];
    for (let row = 1; row < n - 1; row++) {
        const current = new Array(n).fill(unreachable);
        for (let col = row + 1; col < n; col++) {
            let reach = best[col - 1];
            if (best[col] > reach) reach = best[col];
            if (col + 1 < n && best[col + 1] > reach) reach = best[col + 1];
            if (reach >= 0) current[col] = reach + grid[row][col];
        }
        best = current;
    }
    return best[n - 1];
}
