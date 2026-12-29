/**
 * @param {number[][]} grid
 * @return {number}
 */
function minimizeInconvenience(grid) {
    const n = grid.length;
    const dist = grid.map(row => row.map(v => (v === 1 ? 0 : -1)));
    const queue = [];
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < n; c++) {
            if (dist[r][c] === 0) queue.push([r, c]);
        }
    }
    let base = 0; // the largest distance in the grid as it stands
    for (let head = 0; head < queue.length; head++) {
        const [r, c] = queue[head];
        if (dist[r][c] > base) base = dist[r][c]; // the queue hands out the nearest cells first
        for (let dr = -1; dr <= 1; dr++) {
            for (let dc = -1; dc <= 1; dc++) {
                const nr = r + dr, nc = c + dc;
                if (nr >= 0 && nr < n && nc >= 0 && nc < n && dist[nr][nc] < 0) {
                    dist[nr][nc] = dist[r][c] + 1;
                    queue.push([nr, nc]);
                }
            }
        }
    }
    const rowMax = new Array(n).fill(0);
    const colMax = new Array(n).fill(0);
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < n; c++) {
            rowMax[r] = Math.max(rowMax[r], dist[r][c]);
            colMax[c] = Math.max(colMax[c], dist[r][c]);
        }
    }
    const zeros = Array.from({length: n + 1}, () => new Array(n + 1).fill(0));
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < n; c++) {
            zeros[r + 1][c + 1] = zeros[r][c + 1] + zeros[r + 1][c] - zeros[r][c] + (grid[r][c] === 0 ? 1 : 0);
        }
    }
    const feasible = (limit) => {
        if (limit >= base) return true;
        let rFirst = -1, rLast = -1, cFirst = -1, cLast = -1;
        for (let r = 0; r < n; r++) {
            if (rowMax[r] > limit) {
                if (rFirst < 0) rFirst = r;
                rLast = r;
            }
        }
        for (let c = 0; c < n; c++) {
            if (colMax[c] > limit) {
                if (cFirst < 0) cFirst = c;
                cLast = c;
            }
        }
        const loR = Math.max(0, rLast - limit), hiR = Math.min(n - 1, rFirst + limit);
        const loC = Math.max(0, cLast - limit), hiC = Math.min(n - 1, cFirst + limit);
        if (loR > hiR || loC > hiC) return false;
        const count = zeros[hiR + 1][hiC + 1] - zeros[loR][hiC + 1] - zeros[hiR + 1][loC] + zeros[loR][loC];
        return count > 0;
    };
    let lo = 0, hi = base;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (feasible(mid)) hi = mid;
        else lo = mid + 1;
    }
    return lo;
}
