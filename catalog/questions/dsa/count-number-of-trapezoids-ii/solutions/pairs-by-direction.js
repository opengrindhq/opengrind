function countTrapezoids(points) {
    // Segments grouped by direction, then by the line they sit on.
    const lines = new Map();
    // Segments grouped by midpoint (sum of endpoints), then by direction.
    const mids = new Map();
    const gcd = (a, b) => (b === 0 ? a : gcd(b, a % b));
    const n = points.length;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            let dx = points[j][0] - points[i][0];
            let dy = points[j][1] - points[i][1];
            if (dx < 0 || (dx === 0 && dy < 0)) {
                dx = -dx;
                dy = -dy;
            }
            const g = gcd(Math.abs(dx), Math.abs(dy));
            dx /= g;
            dy /= g;
            const c = dy * points[i][0] - dx * points[i][1];
            const dir = `${dx},${dy}`;
            if (!lines.has(dir)) lines.set(dir, new Map());
            const byLine = lines.get(dir);
            byLine.set(c, (byLine.get(c) || 0) + 1);
            const mid = `${points[i][0] + points[j][0]},${points[i][1] + points[j][1]}`;
            if (!mids.has(mid)) mids.set(mid, new Map());
            const byDir = mids.get(mid);
            byDir.set(dir, (byDir.get(dir) || 0) + 1);
        }
    }
    let total = 0;
    for (const byLine of lines.values()) {
        let t = 0, same = 0;
        for (const k of byLine.values()) {
            t += k;
            same += k * k;
        }
        total += (t * t - same) / 2;
    }
    for (const byDir of mids.values()) {
        let t = 0, same = 0;
        for (const k of byDir.values()) {
            t += k;
            same += k * k;
        }
        total -= (t * t - same) / 2;
    }
    return total;
}
