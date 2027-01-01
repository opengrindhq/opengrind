function circleIntersections(cases) {
    const out = [];
    for (const [x1, y1, x2, y2, r1, r2] of cases) {
        const dx = BigInt(x2 - x1);
        const dy = BigInt(y2 - y1);
        const d2 = dx * dx + dy * dy;
        const nearest2 = BigInt(r1 - r2) ** 2n;
        const farthest2 = BigInt(r1 + r2) ** 2n;
        const answer = nearest2 <= d2 && d2 <= farthest2 ? 'YES' : 'NO';
        out.push(answer);
    }
    return out;
}
