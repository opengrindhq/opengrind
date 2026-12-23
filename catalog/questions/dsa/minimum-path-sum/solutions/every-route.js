function minPathSum(grid) {
    const rows = grid.length;
    const cols = grid[0].length;

    // The smallest total from this cell to the finish, counting both.
    function walk(r, c) {
        const value = grid[r][c];
        let total;
        if (r === rows - 1 && c === cols - 1) {
            total = value;  // the finish: nothing left to add
            return total;
        }
        let best = Infinity;
        let move;
        if (r + 1 < rows) {
            move = "down";
            const down = walk(r + 1, c);
            best = down;
        }
        if (c + 1 < cols) {
            move = "right";
            const right = walk(r, c + 1);
            best = Math.min(best, right);
        }
        total = value + best;
        return total;
    }

    const answer = walk(0, 0);
    return answer;
}
