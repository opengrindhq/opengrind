function cheapestRouteCost(start, goal, shortcuts) {
    // Key points: the start, the goal, then the two ends of each shortcut in turn.
    const points = [start, goal];
    for (const [x1, y1, x2, y2] of shortcuts) {
        points.push([x1, y1], [x2, y2]);
    }
    const m = points.length;
    const INF = Number.MAX_SAFE_INTEGER;
    const best = new Array(m).fill(INF);
    const settled = new Array(m).fill(false);
    best[0] = 0;
    for (let step = 0; step < m; step++) {
        let u = -1;
        for (let v = 0; v < m; v++) {
            if (!settled[v] && (u === -1 || best[v] < best[u])) u = v;
        }
        settled[u] = true;
        const [x, y] = points[u];
        const cost = best[u];
        for (let v = 0; v < m; v++) {
            best[v] = Math.min(best[v], cost + Math.abs(points[v][0] - x) + Math.abs(points[v][1] - y));
        }
        // Index 2, 4, 6 and so on is the start of a shortcut, and its end is the next index.
        if (u >= 2 && u % 2 === 0) {
            const ride = cost + shortcuts[(u - 2) / 2][4];
            best[u + 1] = Math.min(best[u + 1], ride);
        }
    }
    return best[1];
}
