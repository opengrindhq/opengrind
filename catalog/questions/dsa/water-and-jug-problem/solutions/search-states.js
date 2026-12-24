function canMeasureWater(x, y, target) {
    // A state is how much water stands in each jug. The set keeps it as one number.
    const seen = new Set([0]);
    const queue = [[0, 0]];
    for (let head = 0; head < queue.length; head++) {
        const [inX, inY] = queue[head];
        const total = inX + inY;
        if (total === target) return true;
        const xToY = Math.min(inX, y - inY);
        const yToX = Math.min(inY, x - inX);
        const moves = [
            [x, inY],
            [inX, y],
            [0, inY],
            [inX, 0],
            [inX - xToY, inY + xToY],
            [inX + yToX, inY - yToX],
        ];
        for (const [nextX, nextY] of moves) {
            const key = nextX * (y + 1) + nextY;
            if (!seen.has(key)) {
                seen.add(key);
                queue.push([nextX, nextY]);
            }
        }
    }
    return false;
}
