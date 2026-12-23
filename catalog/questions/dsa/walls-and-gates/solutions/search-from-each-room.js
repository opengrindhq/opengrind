/**
 * @param {number[][]} rooms
 * @return {void} Do not return anything, modify rooms in-place instead.
 */
function fillDistances(rooms) {
    const INF = 2147483647; // an open room with no distance yet
    const m = rooms.length, n = rooms[0].length;
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            if (rooms[r][c] !== INF) continue;
            const seen = new Set([r * n + c]);
            const queue = [[r, c, 0]];
            let nearest = INF;
            for (let head = 0; head < queue.length; head++) {
                const [y, x, steps] = queue[head];
                if (rooms[y][x] === 0) {
                    nearest = steps;
                    break;
                }
                for (const [ny, nx] of [[y + 1, x], [y - 1, x], [y, x + 1], [y, x - 1]]) {
                    if (ny >= 0 && ny < m && nx >= 0 && nx < n && rooms[ny][nx] !== -1 && !seen.has(ny * n + nx)) {
                        seen.add(ny * n + nx);
                        queue.push([ny, nx, steps + 1]);
                    }
                }
            }
            rooms[r][c] = nearest;
        }
    }
}
