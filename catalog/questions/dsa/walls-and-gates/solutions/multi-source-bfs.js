/**
 * @param {number[][]} rooms
 * @return {void} Do not return anything, modify rooms in-place instead.
 */
function fillDistances(rooms) {
    const INF = 2147483647;
    const m = rooms.length, n = rooms[0].length;
    const queue = [];
    for (let i = 0; i < m; i++)
        for (let j = 0; j < n; j++)
            if (rooms[i][j] === 0) queue.push([i, j]);
    for (let head = 0; head < queue.length; head++) {
        const [i, j] = queue[head];
        for (const [ni, nj] of [[i + 1, j], [i - 1, j], [i, j + 1], [i, j - 1]]) {
            if (ni >= 0 && ni < m && nj >= 0 && nj < n && rooms[ni][nj] === INF) {
                rooms[ni][nj] = rooms[i][j] + 1;
                queue.push([ni, nj]);
            }
        }
    }
}
