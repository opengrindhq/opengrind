/**
 * @param {number[][]} grid
 * @return {number}
 */
function maxDistance(grid) {
    const land = [], water = [];
    grid.forEach((row, r) => row.forEach((cell, c) => (cell === 1 ? land : water).push([r, c])));
    if (land.length === 0 || water.length === 0) return -1;
    const dist = grid.map((row) => row.map((cell) => (cell === 1 ? 0 : -1)));
    let farthest = 0;
    for (const [r, c] of water) {
        const distances = land.map(([lr, lc]) => Math.abs(r - lr) + Math.abs(c - lc));
        dist[r][c] = Math.min(...distances); // only the nearest land counts
        farthest = Math.max(farthest, dist[r][c]);
    }
    return farthest;
}
