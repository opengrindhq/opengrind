function circleIntersections(cases) {
    return cases.map(([x1, y1, x2, y2, r1, r2]) => {
        const dx = BigInt(x1 - x2);
        const dy = BigInt(y1 - y2);
        const d2 = dx * dx + dy * dy;
        const diff = BigInt(r1 - r2);
        const sum = BigInt(r1 + r2);
        return diff * diff <= d2 && d2 <= sum * sum ? 'YES' : 'NO';
    });
}
