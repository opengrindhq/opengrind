function canReach(grid, x, y) {
    const n = grid.length;

    // Can the robot get from this cell to the target?
    function search(r, c) {
        if (r === n || c === n || grid[r][c] === 0) return false; // off the grid, or an obstacle
        if (r === x && c === y) return true; // the target itself
        if (search(r + 1, c)) return true; // down
        return search(r, c + 1); // right
    }

    return search(0, 0);
}
