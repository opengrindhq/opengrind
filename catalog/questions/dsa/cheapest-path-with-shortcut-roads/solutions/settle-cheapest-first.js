function cheapestRouteCost(start, goal, shortcuts) {
    const xs = [start[0], goal[0]];
    const ys = [start[1], goal[1]];
    for (const [x1, y1, x2, y2] of shortcuts) {
        xs.push(x1, x2);
        ys.push(y1, y2);
    }
    const m = xs.length;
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
        for (let v = 0; v < m; v++) {
            best[v] = Math.min(best[v], best[u] + Math.abs(xs[v] - xs[u]) + Math.abs(ys[v] - ys[u]));
        }
        // Index 2, 4, 6 and so on is the start of a shortcut, and its end is the next index.
        if (u >= 2 && u % 2 === 0) {
            best[u + 1] = Math.min(best[u + 1], best[u] + shortcuts[(u - 2) / 2][4]);
        }
    }
    return best[1];
}
