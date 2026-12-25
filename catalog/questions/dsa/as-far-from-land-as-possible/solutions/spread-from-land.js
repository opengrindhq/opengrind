/**
 * @param {number[][]} grid
 * @return {number}
 */
function maxDistance(grid) {
    const n = grid.length;
    const dist = Array.from({length: n}, () => new Array(n).fill(-1));
    const queue = [];
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < n; c++) {
            if (grid[r][c] === 1) {
                dist[r][c] = 0;
                queue.push([r, c]);
            }
        }
    }
    if (queue.length === 0 || queue.length === n * n) return -1;
    const dr = [1, -1, 0, 0];
    const dc = [0, 0, 1, -1];
    let farthest = 0;
    let head = 0; // the front of the queue
    while (head < queue.length) {
        const [r, c] = queue[head];
        head++;
        const distance = dist[r][c] + 1;
        for (let k = 0; k < 4; k++) {
            const nr = r + dr[k], nc = c + dc[k];
            if (nr >= 0 && nr < n && nc >= 0 && nc < n && dist[nr][nc] === -1) {
                dist[nr][nc] = distance;
                farthest = Math.max(farthest, distance);
                queue.push([nr, nc]);
            }
        }
    }
    return farthest;
}
