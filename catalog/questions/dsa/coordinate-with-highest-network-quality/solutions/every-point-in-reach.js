/**
 * @param {number[][]} towers
 * @param {number} radius
 * @return {number[]}
 */
function bestCoordinate(towers, radius) {
    // No tower reaches past its own spot plus the radius, so every point beyond that has quality 0.
    const lastX = Math.max(...towers.map((t) => t[0])) + radius;
    const lastY = Math.max(...towers.map((t) => t[1])) + radius;
    const totals = Array.from({ length: lastX + 1 }, () => new Array(lastY + 1).fill(0));
    for (let x = 0; x <= lastX; x++) {
        for (let y = 0; y <= lastY; y++) {
            const signals = [];
            for (const [tx, ty, q] of towers) {
                const d2 = (x - tx) ** 2 + (y - ty) ** 2;
                if (d2 <= radius * radius) {
                    signals.push(Math.floor(q / (1 + Math.sqrt(d2))));
                } else {
                    signals.push(0);
                }
            }
            totals[x][y] = signals.reduce((sum, signal) => sum + signal, 0);
        }
    }

    // Read the grid by x, then y, so the first of several equal totals is the one kept.
    let bestQuality = -1;
    let best = [0, 0];
    for (let x = 0; x <= lastX; x++) {
        for (let y = 0; y <= lastY; y++) {
            if (totals[x][y] > bestQuality) {
                bestQuality = totals[x][y];
                best = [x, y];
            }
        }
    }
    return best;
}
