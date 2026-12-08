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
    fillSquare(grid, r, c + half, half, base);
    fillSquare(grid, r + half, c + half, half, base + block);
    fillSquare(grid, r + half, c, half, base + 2 * block);
    fillSquare(grid, r, c, half, base + 3 * block);
}
