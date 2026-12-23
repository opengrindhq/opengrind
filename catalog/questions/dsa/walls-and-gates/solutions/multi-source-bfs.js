/**
 * @param {number[][]} rooms
 * @return {void} Do not return anything, modify rooms in-place instead.
 */
function fillDistances(rooms) {
    const INF = 2147483647; // an open room with no distance yet
    const m = rooms.length, n = rooms[0].length;
    const queue = [];
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            if (rooms[r][c] === 0) queue.push([r, c]);
        }
    }
    let head = 0;
    while (head < queue.length) {
        const [r, c] = queue[head];
        head++;
        const distance = rooms[r][c] + 1;
        for (const [nr, nc] of [[r + 1, c], [r - 1, c], [r, c + 1], [r, c - 1]]) {
            if (nr >= 0 && nr < m && nc >= 0 && nc < n && rooms[nr][nc] === INF) {
                rooms[nr][nc] = distance;
                queue.push([nr, nc]);
            }
        }
    }
}
