/**
 * @param {number} row
 * @param {number} col
 * @param {number[][]} cells
 * @return {number}
 */
function latestDayToCross(row, col, cells) {
    const canCross = (day) => {
        const flooded = Array.from({length: row}, () => new Array(col).fill(false));
        for (let i = 0; i < day; i++) flooded[cells[i][0] - 1][cells[i][1] - 1] = true;
        const reached = Array.from({length: row}, () => new Array(col).fill(false));
        const queue = [];
        for (let c = 0; c < col; c++) {
            if (!flooded[0][c]) {
                reached[0][c] = true;
                queue.push([0, c]);
            }
        }
        const steps = [[1, 0], [-1, 0], [0, 1], [0, -1]];
        for (let head = 0; head < queue.length; head++) {
            const [r, c] = queue[head];
            if (r === row - 1) return true;
            for (const [dr, dc] of steps) {
                const nr = r + dr, nc = c + dc;
                if (nr >= 0 && nr < row && nc >= 0 && nc < col && !reached[nr][nc] && !flooded[nr][nc]) {
                    reached[nr][nc] = true;
                    queue.push([nr, nc]);
                }
            }
        }
        return false;
    };
    let low = 0, high = row * col;
    while (high - low > 1) {
        const mid = Math.floor((low + high) / 2);
        if (canCross(mid)) low = mid;  // every earlier day crosses too
        else high = mid;  // no later day crosses either
    }
    return low;
}
