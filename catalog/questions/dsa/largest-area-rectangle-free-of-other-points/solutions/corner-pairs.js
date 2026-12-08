/**
 * @param {number[][]} points
 * @return {number}
 */
function largestFreeRectangle(points) {
    const occupied = new Set(points.map(([x, y]) => x * 101 + y));
    let best = -1;
    for (const [x1, y1] of points) {
        for (const [x2, y2] of points) {
            if (x1 >= x2 || y1 >= y2) continue;
            if (!occupied.has(x1 * 101 + y2) || !occupied.has(x2 * 101 + y1)) continue;
            let blocked = false;
            for (const [x, y] of points) {
                const corner = (x === x1 || x === x2) && (y === y1 || y === y2);
                if (x1 <= x && x <= x2 && y1 <= y && y <= y2 && !corner) {
                    blocked = true;
                    break;
                }
            }
            if (!blocked) best = Math.max(best, (x2 - x1) * (y2 - y1));
        }
    }
    return best;
}
