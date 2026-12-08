/**
 * @param {number[][]} grid
 * @return {number}
 */
function largestIsland(grid) {
    const n = grid.length;
    const dr = [-1, 1, 0, 0], dc = [0, 0, -1, 1];
    const label = Array.from({length: n}, () => new Array(n).fill(0));  // 0 means no island yet
    const sizes = [0];  // sizes[k] is the size of island k; islands are numbered from 1
    for (let si = 0; si < n; si++) {
        for (let sj = 0; sj < n; sj++) {
            if (grid[si][sj] !== 1 || label[si][sj] !== 0) continue;
            const k = sizes.length;
            sizes.push(0);
            label[si][sj] = k;
            const queue = [[si, sj]];
            for (let head = 0; head < queue.length; head++) {
                const [i, j] = queue[head];
                sizes[k]++;
                for (let d = 0; d < 4; d++) {
                    const ni = i + dr[d], nj = j + dc[d];
                    if (ni >= 0 && ni < n && nj >= 0 && nj < n && grid[ni][nj] === 1 && label[ni][nj] === 0) {
                        label[ni][nj] = k;
                        queue.push([ni, nj]);
                    }
                }
            }
        }
    }
    let best = 0;
    for (let k = 1; k < sizes.length; k++) best = Math.max(best, sizes[k]);  // the answer if nothing is flipped
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            if (grid[i][j] !== 0) continue;
            // Count each island once, even when several sides of this zero touch it.
            const seen = new Set();
            for (let d = 0; d < 4; d++) {
                const ni = i + dr[d], nj = j + dc[d];
                if (ni >= 0 && ni < n && nj >= 0 && nj < n && label[ni][nj] !== 0) seen.add(label[ni][nj]);
            }
            let total = 1;
            for (const k of seen) total += sizes[k];
            best = Math.max(best, total);
        }
    }
    return best;
}
