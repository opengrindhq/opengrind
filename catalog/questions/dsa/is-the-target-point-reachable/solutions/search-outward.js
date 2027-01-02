function isReachable(targetX, targetY) {
    const target = `${targetX},${targetY}`;
    const limit = 2 * Math.max(targetX, targetY);
    const reached = new Set(["1,1"]);
    let wave = [[1, 1]];
    while (wave.length > 0 && !reached.has(target)) {
        const nextWave = [];
        for (const [x, y] of wave) {
            for (const point of [[x, y - x], [x - y, y], [2 * x, y], [x, 2 * y]]) {
                const inside = Math.min(...point) >= 1 && Math.max(...point) <= limit;
                if (inside && !reached.has(point.join(","))) {
                    reached.add(point.join(","));
                    nextWave.push(point);
                }
            }
        }
        wave = nextWave;
    }
    return reached.has(target);
}
