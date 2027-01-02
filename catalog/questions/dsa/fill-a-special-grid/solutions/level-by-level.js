/**
 * @param {number} n
 * @return {number[][]}
 */
function fillSpecialGrid(n) {
    const size = 1 << n;
    const grid = Array.from({ length: size }, () => new Array(size).fill(0));
    let span = size;
    while (span > 1) {
        const half = span / 2;
        const block = half * half;
        // What a cell gains for the quarter it is in, in every square of side span.
        const adds = [[3 * block, 0], [2 * block, block]];
        for (let r = 0; r < size; r++) {
            const down = Math.floor(r / half) % 2;  // 0 in the top half of its square, 1 in the bottom half
            const gains = adds[down];
            for (let c = 0; c < size; c++) {
                grid[r][c] += gains[Math.floor(c / half) % 2];
            }
        }
        span = half;
    }
    return grid;
}
