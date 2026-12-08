function maximumMinimumPath(grid) {
    const m = grid.length, n = grid[0].length;
    const values = [...new Set(grid.flat())].sort((a, b) => a - b);

    const reachable = (threshold) => {
        if (grid[0][0] < threshold) return false;
        const seen = Array.from({ length: m }, () => new Array(n).fill(false));
        const queue = [[0, 0]];
        seen[0][0] = true;
        for (let head = 0; head < queue.length; head++) {
            const [i, j] = queue[head];
            if (i === m - 1 && j === n - 1) return true;
            for (const [di, dj] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) {
                const x = i + di, y = j + dj;
                if (x >= 0 && x < m && y >= 0 && y < n && !seen[x][y] && grid[x][y] >= threshold) {
                    seen[x][y] = true;
                    queue.push([x, y]);
                }
            }
        }
        return false;
    };

    let lo = 0, hi = values.length - 1;
    while (lo < hi) {
        const mid = (lo + hi + 1) >> 1;
        if (reachable(values[mid])) lo = mid;
        else hi = mid - 1;
    }
    return values[lo];
}
