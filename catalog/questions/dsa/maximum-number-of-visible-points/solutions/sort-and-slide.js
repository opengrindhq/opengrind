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
    dirs.sort((a, b) => a - b);
    const n = dirs.length;
    // Each direction again a full turn later, so a wedge can pass east.
    const doubled = dirs.concat(dirs.map((d) => d + 360));
    let best = 0, j = 0;
    for (let i = 0; i < n; i++) {
        const start = doubled[i];
        const edge = start + angle;
        while (j < i + n && doubled[j] <= edge + eps) j++;
        const seen = j - i;
        best = Math.max(best, seen);
    }
    return best + atSpot;
}
