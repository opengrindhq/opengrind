/**
 * @param {number} x
 * @param {number} y
 * @return {number}
 */
function minKnightMoves(x, y) {
    const margin = 4; // room for a route that swings past the origin or the target
    const loX = Math.min(0, x) - margin, hiX = Math.max(0, x) + margin;
    const loY = Math.min(0, y) - margin, hiY = Math.max(0, y) + margin;
    const w = hiX - loX + 1, h = hiY - loY + 1;
    const jumps = [[1, 2], [2, 1], [2, -1], [1, -2], [-1, -2], [-2, -1], [-2, 1], [-1, 2]];
    // The fewest moves to each square; null is no number yet.
    const dist = Array.from({ length: w }, () => new Array(h).fill(null));
    dist[0 - loX][0 - loY] = 0;
    const queue = [[0, 0]];
    for (let head = 0; head < queue.length; head++) {
        const [cx, cy] = queue[head];
        const moves = dist[cx - loX][cy - loY];
        if (cx === x && cy === y) return moves;
        for (const [dx, dy] of jumps) {
            const nx = cx + dx, ny = cy + dy;
            if (nx < loX || nx > hiX || ny < loY || ny > hiY) continue;
            if (dist[nx - loX][ny - loY] !== null) continue;
            dist[nx - loX][ny - loY] = moves + 1;
            queue.push([nx, ny]);
        }
    }
    return -1;
}
