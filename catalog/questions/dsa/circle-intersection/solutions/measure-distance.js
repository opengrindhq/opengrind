function circleIntersections(cases) {
    const out = [];
    for (const [x1, y1, x2, y2, r1, r2] of cases) {
        const dx = BigInt(Math.abs(x1 - x2));
        const dy = BigInt(Math.abs(y1 - y2));
        const d2 = dx * dx + dy * dy;
        const down = wholeRoot(d2, dx + dy);
        const up = down * down === d2 ? down : down + 1n;
        const nearest = BigInt(Math.abs(r1 - r2));
        const farthest = BigInt(r1 + r2);
        const answer = nearest <= down && up <= farthest ? 'YES' : 'NO';
        out.push(answer);
    }
    return out;
}

// The largest whole number whose square is at most `square`. It is never above `high`.
function wholeRoot(square, high) {
    let low = 0n;
    while (low < high) {
        const mid = (low + high + 1n) / 2n;
        if (mid <= square / mid) low = mid;
        else high = mid - 1n;
    }
    return low;
}
