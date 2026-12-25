function isReachableAtTime(sx, sy, fx, fy, t) {
    let cells = new Map([[`${sx},${sy}`, [sx, sy]]]);
    for (let second = 0; second < t; second++) {
        const next = new Map();
        for (const [x, y] of cells.values()) {
            for (let stepX = -1; stepX <= 1; stepX++) {
                for (let stepY = -1; stepY <= 1; stepY++) {
                    if (stepX !== 0 || stepY !== 0) next.set(`${x + stepX},${y + stepY}`, [x + stepX, y + stepY]);
                }
            }
        }
        cells = next;
    }
    return cells.has(`${fx},${fy}`);
}
