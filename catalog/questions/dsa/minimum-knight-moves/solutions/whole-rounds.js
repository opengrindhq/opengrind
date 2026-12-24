/**
 * @param {number} x
 * @param {number} y
 * @return {number}
 */
function minKnightMoves(x, y) {
    const jumps = [[1, 2], [2, 1], [2, -1], [1, -2], [-1, -2], [-2, -1], [-2, 1], [-1, 2]];
    // A square and its mirror images take the same number of moves, so Math.abs folds the board onto one quarter.
    const target = `${Math.abs(y)},${Math.abs(x)}`;
    let newest = [[0, 0]]; // the squares first reached in this round, each a row and a column
    const seen = new Set(["0,0"]);
    let moves = 0;
    while (!seen.has(target)) {
        moves++;
        const reached = [];
        for (const [row, col] of newest) {
            for (const [dx, dy] of jumps) {
                const r = Math.abs(row + dy), c = Math.abs(col + dx);
                if (seen.has(`${r},${c}`)) continue;
                seen.add(`${r},${c}`);
                reached.push([r, c]);
            }
        }
        newest = reached;
    }
    return moves;
}
