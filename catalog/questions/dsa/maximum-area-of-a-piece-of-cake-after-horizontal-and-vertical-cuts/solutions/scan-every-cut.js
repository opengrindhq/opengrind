const MOD = 1000000007n;

function widestGap(length, cuts) {
    const points = [0, ...cuts, length];
    let best = 0;
    for (let i = 1; i < points.length; i++) {
        const end = points[i];
        let start = 0;
        for (const point of points) {
            if (point < end) start = Math.max(start, point);
        }
        const gap = end - start;
        best = Math.max(best, gap);
    }
    return best;
}

function maxArea(h, w, horizontalCuts, verticalCuts) {
    const tallest = widestGap(h, horizontalCuts);
    const widest = widestGap(w, verticalCuts);
    const area = BigInt(tallest) * BigInt(widest);
    return Number(area % MOD);
}
