/**
 * @param {number} x
 * @param {number} y
 * @return {number}
 */
function minKnightMoves(x, y) {
    const margin = 4;
    const loX = Math.min(0, x) - margin, hiX = Math.max(0, x) + margin;
    const loY = Math.min(0, y) - margin, hiY = Math.max(0, y) + margin;
    const moves = [[1, 2], [2, 1], [2, -1], [1, -2], [-1, -2], [-2, -1], [-2, 1], [-1, 2]];
    const dist = new Map([["0,0", 0]]);
    const queue = [[0, 0]];
    for (let head = 0; head < queue.length; head++) {
        const [cx, cy] = queue[head];
        if (cx === x && cy === y) return dist.get(`${cx},${cy}`);
        for (const [dx, dy] of moves) {
            const nx = cx + dx, ny = cy + dy, key = `${nx},${ny}`;
            if (nx < loX || nx > hiX || ny < loY || ny > hiY || dist.has(key)) continue;
            dist.set(key, dist.get(`${cx},${cy}`) + 1);
            queue.push([nx, ny]);
        }
    }
    return -1;
}
