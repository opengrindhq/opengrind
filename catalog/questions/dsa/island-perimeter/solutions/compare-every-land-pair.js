/**
 * @param {number[][]} grid
 * @return {number}
 */
function islandPerimeter(grid) {
    const cells = [];
    for (let r = 0; r < grid.length; r++) {
        for (let c = 0; c < grid[0].length; c++) {
            if (grid[r][c] === 1) cells.push([r, c]);
        }
    }
    let touching = 0;
    for (let i = 0; i + 1 < cells.length; i++) {
        for (let j = i + 1; j < cells.length; j++) {
            const [r1, c1] = cells[i], [r2, c2] = cells[j];
            if (Math.abs(r1 - r2) + Math.abs(c1 - c2) === 1) touching++;
        }
    }
    // Each touching pair hides two sides from the outline.
    return 4 * cells.length - 2 * touching;
}
