function solveQuadratic(a, b, c) {
    const d = b * b - 4 * a * c;
    if (d < 0) return [-1, -1];
    const s = Math.sqrt(d);
    const r1 = (-b + s) / (2 * a);
    const r2 = (-b - s) / (2 * a);
    return [Math.floor(Math.max(r1, r2)), Math.floor(Math.min(r1, r2))];
}
