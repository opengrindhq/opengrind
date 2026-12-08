function lineIntersection(a, b, p, q) {
    const d1x = b[0] - a[0], d1y = b[1] - a[1];
    const d2x = q[0] - p[0], d2y = q[1] - p[1];
    const denom = d1x * d2y - d1y * d2x;
    if (denom === 0) return [-1, -1];
    const t = ((p[0] - a[0]) * d2y - (p[1] - a[1]) * d2x) / denom;
    return [a[0] + t * d1x, a[1] + t * d1y];
}
