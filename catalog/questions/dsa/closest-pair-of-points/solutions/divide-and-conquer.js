function dist(a, b) {
    const dx = a[0] - b[0];
    const dy = a[1] - b[1];
    return dx * dx + dy * dy;
}

function byY(a, b) {
    return a[1] - b[1];
}

function solve(pts, lo, hi) {
    if (hi - lo <= 3) {
        let best = Infinity;
        for (let i = lo; i < hi; i++)
            for (let j = i + 1; j < hi; j++)
                best = Math.min(best, dist(pts[i], pts[j]));
        return [best, pts.slice(lo, hi).sort(byY)];
    }
    const mid = (lo + hi) >> 1;
    const midX = pts[mid][0];
    const [bestLeft, left] = solve(pts, lo, mid);
    const [bestRight, right] = solve(pts, mid, hi);
    let best = Math.min(bestLeft, bestRight);
    const merged = left.concat(right).sort(byY);
    const strip = merged.filter(p => (p[0] - midX) * (p[0] - midX) < best);
    for (let i = 0; i < strip.length; i++) {
        for (let j = i + 1; j < strip.length; j++) {
            const dy = strip[j][1] - strip[i][1];
            const gap = dy * dy;
            if (gap >= best) break;
            const d = dist(strip[i], strip[j]);
            best = Math.min(best, d);
        }
    }
    return [best, merged];
}

function closestPair(points) {
    const pts = points.map(p => [p[0], p[1]]);
    pts.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    return solve(pts, 0, pts.length)[0];
}
