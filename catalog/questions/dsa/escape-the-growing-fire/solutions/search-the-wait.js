function maximumMinutes(grid) {
    const FOREVER = 1000000000;
    const rows = grid.length, cols = grid[0].length;

    // The cells beside this one, inside the grid, that are not walls.
    const neighbours = (r, c) => [[r + 1, c], [r - 1, c], [r, c + 1], [r, c - 1]].filter(
        ([nr, nc]) => nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] !== 2);

    // fire[r][c]: the minute the fire reaches the cell if it starts now; Infinity if it never does.
    const fire = grid.map(row => row.map(cell => (cell === 1 ? 0 : Infinity)));
    let burning = [];
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (grid[r][c] === 1) burning.push([r, c]);
        }
    }
    let minute = 0;
    while (burning.length > 0) {
        minute++;
        const caught = [];
        for (const [r, c] of burning) {
            for (const [nr, nc] of neighbours(r, c)) {
                if (fire[nr][nc] === Infinity) {
                    fire[nr][nc] = minute;
                    caught.push([nr, nc]);
                }
            }
        }
        burning = caught;
    }

    // Wait, then walk. Returns the minute you arrive at each cell, or null where you can't get in time.
    const walk = (wait) => {
        const arrive = Array.from({ length: rows }, () => new Array(cols).fill(null));
        if (wait >= fire[0][0]) return arrive; // the fire reached the start while you waited
        arrive[0][0] = wait;
        const queue = [[0, 0]];
        for (let head = 0; head < queue.length; head++) {
            const [r, c] = queue[head];
            for (const [nr, nc] of neighbours(r, c)) {
                if (arrive[nr][nc] !== null) continue;
                const minute = arrive[r][c] + 1;
                if (nr === rows - 1 && nc === cols - 1) {
                    if (minute <= fire[nr][nc]) { // the same minute is fine at the safehouse only
                        arrive[nr][nc] = minute;
                        return arrive;
                    }
                } else if (minute < fire[nr][nc]) {
                    arrive[nr][nc] = minute;
                    queue.push([nr, nc]);
                }
            }
        }
        return arrive;
    };

    let arrive = walk(0);
    if (arrive[rows - 1][cols - 1] === null) return -1;
    if (walk(FOREVER)[rows - 1][cols - 1] !== null) return FOREVER;
    // Waiting rows * cols minutes outlasts every fire time, so it fails just as waiting forever does.
    let low = 0, high = rows * cols;
    while (high - low > 1) {
        const middle = Math.floor((low + high) / 2);
        arrive = walk(middle);
        if (arrive[rows - 1][cols - 1] !== null) {
            low = middle; // every shorter wait works too
        } else {
            high = middle; // every longer wait fails too
        }
    }
    return low;
}
