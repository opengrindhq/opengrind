/**
 * @param {number[][]} grid
 * @param {number} k
 * @return {number[][]}
 */
function rotateGrid(grid, k) {
    const m = grid.length, n = grid[0].length;
    const result = grid.map((row) => [...row]);
    for (let layer = 0; layer < Math.floor(Math.min(m, n) / 2); layer++) {
        const top = layer, left = layer;
        const bottom = m - 1 - layer, right = n - 1 - layer;
        // The ring's cells in clockwise order, starting at the top-left corner.
        const cells = [];
        for (let c = left; c < right; c++) cells.push([top, c]);
        for (let r = top; r < bottom; r++) cells.push([r, right]);
        for (let c = right; c > left; c--) cells.push([bottom, c]);
        for (let r = bottom; r > top; r--) cells.push([r, left]);
        const size = cells.length;
        const values = cells.map(([r, c]) => grid[r][c]);
        const shift = k % size;
        cells.forEach(([r, c], i) => {
            // After k turns, the value `shift` places ahead has arrived at this cell.
            const source = (i + shift) % size;
            result[r][c] = values[source];
        });
    }
    return result;
}
