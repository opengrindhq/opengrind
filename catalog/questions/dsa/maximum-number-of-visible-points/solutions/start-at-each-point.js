/**
 * @param {number[][]} points
 * @param {number} angle
 * @param {number[]} location
 * @return {number}
 */
function visiblePoints(points, angle, location) {
    const eps = 1e-9;
    const [px, py] = location;
    let atSpot = 0;
    const dirs = [];
    for (const [x, y] of points) {
        const dx = x - px, dy = y - py;
        if (dx === 0 && dy === 0) {
            atSpot++;  // always seen, whichever way the watcher faces
            continue;
        }
        let d = Math.atan2(dy, dx) * 180 / Math.PI;
        if (d < 0) d += 360;
        dirs.push(d);
    }
    let best = 0;
    // Some best wedge starts at one of the directions, so try each direction as its start.
    for (const start of dirs) {
        // How far counterclockwise each direction is from the start.
        const gaps = dirs.map((d) => (d - start + 360) % 360);
        let seen = 0;
        for (const gap of gaps) {
            if (gap <= angle + eps || gap >= 360 - eps) seen++;
        }
        best = Math.max(best, seen);
    }
    return best + atSpot;
}
