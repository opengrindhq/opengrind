function maximumMinimumPath(grid) {
    const m = grid.length, n = grid[0].length;
    const values = [...new Set(grid.flat())].sort((a, b) => a - b);

    // The cells reached from the top-left through cells of at least score. It stops at the corner.
    const search = (score) => {
        const reached = Array.from({ length: m }, () => new Array(n).fill(false));
        if (grid[0][0] < score) return reached;
        const queue = [[0, 0]];
        reached[0][0] = true;
        for (let head = 0; head < queue.length; head++) {
            const [i, j] = queue[head];
            if (i === m - 1 && j === n - 1) break;
            for (const [x, y] of [[i + 1, j], [i - 1, j], [i, j + 1], [i, j - 1]]) {
                if (x >= 0 && x < m && y >= 0 && y < n && !reached[x][y] && grid[x][y] >= score) {
                    reached[x][y] = true;
                    queue.push([x, y]);
                }
            }
        }
        return reached;
    };

    let lo = 0, hi = values.length - 1;
    while (lo < hi) {
        const mid = Math.floor((lo + hi + 1) / 2); // rounds up, so lo = mid always moves lo
        const score = values[mid];
        const reached = search(score);
        if (reached[m - 1][n - 1]) lo = mid; // every lower score works too
        else hi = mid - 1; // every higher score fails too
    }
    return values[lo];
}
