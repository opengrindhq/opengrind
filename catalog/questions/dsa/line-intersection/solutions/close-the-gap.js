function lineIntersection(a, b, p, q) {
    const abx = b[0] - a[0], aby = b[1] - a[1];
    if (p[0] === q[0]) {
        // PQ goes straight up, so it has no single height at an x. Read AB's height there.
        if (abx === 0) return [-1, -1];
        return [p[0], a[1] + aby * (p[0] - a[0]) / abx];
    }
    const gapA = pqAbove(a[0], a[1], p, q);
    const gapB = pqAbove(b[0], b[1], p, q);
    const closes = gapA - gapB;
    if (closes === 0) return [-1, -1];
    const steps = gapA / closes;
    const x = a[0] + steps * abx, y = a[1] + steps * aby;
    return [x, y];
}

// How far line PQ is above the point (x, y). Below zero when PQ is under it.
function pqAbove(x, y, p, q) {
    return ((p[1] - y) * (q[0] - p[0]) + (q[1] - p[1]) * (x - p[0])) / (q[0] - p[0]);
}
