/**
 * @param {number[][]} grid
 * @return {number}
 */
function minimumMoves(grid) {
    const n = grid.length;
    const isFree = (r, c) => r >= 0 && r < n && c >= 0 && c < n && grid[r][c] === 0;
    const index = (r, c, up) => (r * n + c) * 2 + up;
    // dist holds the move count to reach each position, or -1 if not reached yet.
    const dist = new Array(n * n * 2).fill(-1);
    const queue = [[0, 0, 0]];
    dist[index(0, 0, 0)] = 0;
    for (let head = 0; head < queue.length; head++) {
        const [r, c, up] = queue[head];
        const d = dist[index(r, c, up)];
        if (r === n - 1 && c === n - 2 && up === 0) return d;
        const next = [];
        if (up === 1) {
            if (isFree(r, c + 1) && isFree(r + 1, c + 1)) next.push([r, c + 1, 1], [r, c, 0]);
            if (isFree(r + 2, c)) next.push([r + 1, c, 1]);
        } else {
            if (isFree(r, c + 2)) next.push([r, c + 1, 0]);
            if (isFree(r + 1, c) && isFree(r + 1, c + 1)) next.push([r + 1, c, 0], [r, c, 1]);
        }
        for (const t of next) {
            const k = index(t[0], t[1], t[2]);
            if (dist[k] < 0) {
                dist[k] = d + 1;
                queue.push(t);
            }
        }
    }
    return -1;
}
