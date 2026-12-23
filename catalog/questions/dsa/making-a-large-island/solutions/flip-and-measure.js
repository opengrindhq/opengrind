/**
 * @param {number[][]} grid
 * @return {number}
 */
function largestIsland(grid) {
    const n = grid.length;
    const dr = [-1, 1, 0, 0], dc = [0, 0, -1, 1];
    let best = 0;
    for (let si = 0; si < n; si++) {
        for (let sj = 0; sj < n; sj++) {
            if (grid[si][sj] === 1) continue;
            grid[si][sj] = 1;  // flip this zero, measure the island it joins, then put the zero back
            const seen = Array.from({length: n}, () => new Array(n).fill(false));
            seen[si][sj] = true;
            const queue = [[si, sj]];
            for (let head = 0; head < queue.length; head++) {
                const [i, j] = queue[head];
                for (let d = 0; d < 4; d++) {
                    const ni = i + dr[d], nj = j + dc[d];
                    if (ni >= 0 && ni < n && nj >= 0 && nj < n && grid[ni][nj] === 1 && !seen[ni][nj]) {
                        seen[ni][nj] = true;
                        queue.push([ni, nj]);
                    }
                }
            }
            const size = queue.length;
            best = Math.max(best, size);
            grid[si][sj] = 0;
        }
    }
    return best > 0 ? best : n * n;  // with no zero at all, the grid is one island
}
