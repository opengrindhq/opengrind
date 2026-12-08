function maximumMinutes(grid) {
    const FOREVER = 1000000000;
    const UNREACHED = 2000000000;
    const rows = grid.length, cols = grid[0].length;
    const moves = [[1, 0], [-1, 0], [0, 1], [0, -1]];

    // fire[r][c]: the minute the fire reaches the cell if it starts now.
    const fire = Array.from({ length: rows }, () => new Array(cols).fill(UNREACHED));
    let queue = [];
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (grid[r][c] === 1) {
                fire[r][c] = 0;
                queue.push([r, c]);
            }
        }
    }
    for (let head = 0; head < queue.length; head++) {
        const [r, c] = queue[head];
        for (const [dr, dc] of moves) {
            const nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] !== 2 && fire[nr][nc] === UNREACHED) {
                fire[nr][nc] = fire[r][c] + 1;
                queue.push([nr, nc]);
            }
        }
    }

    // Walk from the start after waiting `wait` minutes; a cell is entered only before the fire reaches it,
    // and the safehouse may be reached in the same minute the fire arrives.
    const canWait = (wait) => {
        if (wait >= fire[0][0]) return false;
        const steps = Array.from({ length: rows }, () => new Array(cols).fill(-1));
        steps[0][0] = 0;
        const walk = [[0, 0]];
        for (let head = 0; head < walk.length; head++) {
            const [r, c] = walk[head];
            for (const [dr, dc] of moves) {
                const nr = r + dr, nc = c + dc;
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] === 2 || steps[nr][nc] !== -1) continue;
                const arrive = wait + steps[r][c] + 1;
                if (nr === rows - 1 && nc === cols - 1) {
                    if (arrive <= fire[nr][nc]) return true;
                } else if (arrive < fire[nr][nc]) {
                    steps[nr][nc] = steps[r][c] + 1;
                    walk.push([nr, nc]);
                }
            }
        }
        return false;
    };

    if (!canWait(0)) return -1;
    if (canWait(FOREVER)) return FOREVER;
    let low = 0, high = rows * cols;
    while (high - low > 1) {
        const middle = Math.floor((low + high) / 2);
        if (canWait(middle)) {
            low = middle;
        } else {
            high = middle;
        }
    }
    return low;
}
