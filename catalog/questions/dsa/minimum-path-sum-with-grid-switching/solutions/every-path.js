/**
 * @param {number[][]} grid1
 * @param {number[][]} grid2
 * @param {number} switch_cost
 * @return {number}
 */
function minSwitchingPathSum(grid1, grid2, switch_cost) {
    const rows = grid1.length, cols = grid1[0].length;
    const INF = 1e9;  // more than any path can cost

    // The smallest cost from this cell to the end, standing in grid 1 or 2, counting both cells.
    function walk(r, c, side) {
        const value = side === 1 ? grid1[r][c] : grid2[r][c];
        let total;
        if (r === rows - 1 && c === cols - 1) {
            total = value;  // the end: nothing left to add
            return total;
        }
        const other = side === 1 ? 2 : 1;
        let stay = INF, switched = INF;
        if (r + 1 < rows) {
            stay = walk(r + 1, c, side);
            switched = switch_cost + walk(r + 1, c, other);
        }
        if (c + 1 < cols) {
            stay = Math.min(stay, walk(r, c + 1, side));
            switched = Math.min(switched, switch_cost + walk(r, c + 1, other));
        }
        const best = Math.min(stay, switched);
        total = value + best;
        return total;
    }

    const answer = walk(0, 0, 1);
    return answer;
}
