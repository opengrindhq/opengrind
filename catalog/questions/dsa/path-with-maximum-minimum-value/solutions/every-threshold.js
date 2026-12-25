function maximumMinimumPath(grid) {
    const m = grid.length, n = grid[0].length;
    const values = [...new Set(grid.flat())].sort((a, b) => b - a);
    for (const score of values) {
        if (grid[0][0] < score) continue;
        const reached = Array.from({ length: m }, () => new Array(n).fill(false));
        const todo = [[0, 0]];
        reached[0][0] = true;
        while (todo.length > 0) {
            const [i, j] = todo.pop();
            if (i === m - 1 && j === n - 1) return score;
            for (const [x, y] of [[i + 1, j], [i - 1, j], [i, j + 1], [i, j - 1]]) {
                if (x >= 0 && x < m && y >= 0 && y < n && !reached[x][y] && grid[x][y] >= score) {
                    reached[x][y] = true;
                    todo.push([x, y]);
                }
            }
        }
    }
    return -1;
}
