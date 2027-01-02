function lexSmallestPath(grid) {
    const n = grid.length, m = grid[0].length;

    // Can a route continue through (r, c)? If so, path is left holding it.
    function walk(r, c, path) {
        if (r === n || c === m || grid[r][c] === 1) return false;
        path.push([r, c]);
        if (r === n - 1 && c === m - 1) return true;
        // right first: the smaller next cell
        if (walk(r, c + 1, path) || walk(r + 1, c, path)) return true;
        path.pop();  // neither move worked, so back up
        return false;
    }

    const route = [];
    return walk(0, 0, route) ? route : [[-1, -1]];
}
