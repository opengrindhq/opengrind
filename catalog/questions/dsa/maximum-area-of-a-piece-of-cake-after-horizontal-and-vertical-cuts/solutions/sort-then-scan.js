const MOD = 1000000007n;

function widestGap(length, cuts) {
    const points = [...cuts].sort((a, b) => a - b);
    let best = 0;
    let previous = 0;
    for (const cut of points) {
        best = Math.max(best, cut - previous);
        previous = cut;
    }
    return Math.max(best, length - previous);
}

function maxArea(h, w, horizontalCuts, verticalCuts) {
    const product = BigInt(widestGap(h, horizontalCuts)) * BigInt(widestGap(w, verticalCuts));
    return Number(product % MOD);
}
