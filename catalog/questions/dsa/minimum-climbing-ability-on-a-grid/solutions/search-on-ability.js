function minClimbingAbility(grid, startRow, startCol, endRow, endCol) {
    const rows = grid.length;
    const cols = grid[0].length;
    const reachable = (k) => {
        const seen = Array.from({length: rows}, () => new Array(cols).fill(false));
        const queue = [[startRow, startCol]];
        seen[startRow][startCol] = true;
        for (let head = 0; head < queue.length; head++) {
            const [r, c] = queue[head];
            if (r === endRow && c === endCol) return true;
            const steps = [[r + 1, c], [r - 1, c], [r, c + 1], [r, c - 1]];
            for (const [nr, nc] of steps) {
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !seen[nr][nc] && grid[nr][nc] === '.') {
                    seen[nr][nc] = true;
                    queue.push([nr, nc]);
                }
            }
            for (let d = 1; d <= Math.min(k, r); d++) {
                const nr = r - d;
                if (!seen[nr][c] && grid[nr][c] === '.') {
                    seen[nr][c] = true;
                    queue.push([nr, c]);
                }
            }
        }
        return false;
    };
    if (!reachable(rows - 1)) return -1;
    let lo = 0, hi = rows - 1;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (reachable(mid)) hi = mid;
        else lo = mid + 1;
    }
    return lo;
}
