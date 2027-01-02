function getMinDistSum(positions) {
    const n = positions.length;
    let x = 0, y = 0;
    for (const [px, py] of positions) {
        x += px;
        y += py;
    }
    x /= n;
    y /= n;
    for (let round = 0; round < 5000; round++) {
        let wx = 0, wy = 0, total = 0;
        for (const [px, py] of positions) {
            const d = Math.hypot(px - x, py - y);
            if (d < 1e-12) continue;
            wx += px / d;
            wy += py / d;
            total += 1 / d;
        }
        if (total === 0) break;
        const nx = wx / total, ny = wy / total;
        const moved = Math.abs(nx - x) + Math.abs(ny - y);
        x = nx;
        y = ny;
        if (moved < 1e-11) break;
    }
    const totalAt = (cx, cy) => {
        let sum = 0;
        for (const [px, py] of positions) sum += Math.hypot(px - cx, py - cy);
        return sum;
    };
    // The rounds can leave a customer's own spot, so try those spots too.
    let best = totalAt(x, y);
    for (const [px, py] of positions) best = Math.min(best, totalAt(px, py));
    return best;
}
