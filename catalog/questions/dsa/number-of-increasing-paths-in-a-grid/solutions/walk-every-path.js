function countPaths(grid) {
    const steps = [[-1, 0], [1, 0], [0, -1], [0, 1]];
    const m = grid.length, n = grid[0].length;
    const starts = Array.from({ length: m }, () => new Array(n).fill(0)); // paths that start at each cell
    const walked = Array.from({ length: m }, () => new Array(n).fill(0)); // times each cell is walked onto
    let total = 0;
    for (let si = 0; si < m; si++) {
        for (let sj = 0; sj < n; sj++) {
            // Walk every increasing path that starts here, one cell at a time.
            let found = 0;
            const stack = [[si, sj]];
            while (stack.length > 0) {
                const [i, j] = stack.pop();
                found++; // one more path, ending on this cell
                walked[i][j]++;
                for (const [di, dj] of steps) {
                    const a = i + di, b = j + dj;
                    if (a >= 0 && a < m && b >= 0 && b < n && grid[a][b] > grid[i][j]) stack.push([a, b]);
                }
            }
            total += found;
            starts[si][sj] = found;
        }
    }
    return total % 1000000007;
}
