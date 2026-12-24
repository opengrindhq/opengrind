/**
 * @param {number} rows
 * @param {number} cols
 * @param {number} rStart
 * @param {number} cStart
 * @return {number[][]}
 */
function spiralWalk(rows, cols, rStart, cStart) {
    // East, south, west, north: clockwise on screen, since rows grow downward.
    const moves = [[0, 1], [1, 0], [0, -1], [-1, 0]];
    const total = rows * cols;
    const cells = [[rStart, cStart]];
    let row = rStart, col = cStart;
    let leg = 1, turn = 0;
    while (cells.length < total) {
        // Each leg length is used for two legs in a row.
        for (let pass = 0; pass < 2; pass++) {
            const [dr, dc] = moves[turn];
            for (let step = 0; step < leg; step++) {
                row += dr;
                col += dc;
                const inside = row >= 0 && row < rows && col >= 0 && col < cols;
                if (inside) {
                    cells.push([row, col]);
                    if (cells.length === total) {
                        return cells;
                    }
                }
            }
            turn = (turn + 1) % 4;
        }
        leg++;
    }
    return cells;
}
