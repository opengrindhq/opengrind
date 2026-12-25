/**
 * @param {number[][]} isWater
 * @return {number[][]}
 */
function highestPeak(isWater) {
    const water = [], land = [];
    isWater.forEach((row, r) => row.forEach((cell, c) => (cell === 1 ? water : land).push([r, c])));
    const height = isWater.map((row) => row.map((cell) => (cell === 1 ? 0 : -1)));
    for (const [r, c] of land) {
        const limits = water.map(([wr, wc]) => Math.abs(r - wr) + Math.abs(c - wc));
        // Every limit must hold, so the lowest decides.
        height[r][c] = limits.reduce((lowest, limit) => Math.min(lowest, limit));
    }
    return height;
}
