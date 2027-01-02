/**
 * @param {number} n
 * @return {number[][]}
 */
function fillSpecialGrid(n) {
    const size = 1 << n;
    const grid = Array.from({ length: size }, () => new Array(size).fill(0));
    fillSquare(grid, 0, 0, size, 0);
    return grid;
}

function fillSquare(grid, r, c, span, base) {
    if (span === 1) {
        grid[r][c] = base;
        return;
    }
    const half = span / 2;
    const block = half * half;
    // The first value of each quarter, laid out as the quarters are.
    const starts = [[base + 3 * block, base], [base + 2 * block, base + block]];
    fillSquare(grid, r, c + half, half, starts[0][1]);
    fillSquare(grid, r + half, c + half, half, starts[1][1]);
    fillSquare(grid, r + half, c, half, starts[1][0]);
    fillSquare(grid, r, c, half, starts[0][0]);
}
