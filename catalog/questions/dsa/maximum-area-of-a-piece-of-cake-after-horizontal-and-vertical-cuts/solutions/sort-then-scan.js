const MOD = 1000000007n;

function widestGap(length, cuts) {
    const points = [0, ...cuts, length].sort((a, b) => a - b);
    let best = 0;
    for (let i = 1; i < points.length; i++) {
        const start = points[i - 1];
        const end = points[i];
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
