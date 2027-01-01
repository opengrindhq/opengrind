/**
 * @param {number[]} lows
 * @param {number[]} highs
 * @param {number} budget
 * @return {number}
 */
function maxMedian(lows, highs, budget) {
    const n = lows.length;
    const need = Math.floor((n + 1) / 2);
    const base = lows.reduce((a, b) => a + b, 0);
    let lo = 1;
    let hi = highs.reduce((a, b) => Math.max(a, b), 0);
    while (lo < hi) {
        const mid = Math.floor((lo + hi + 1) / 2);
        const reach = [];
        for (let i = 0; i < n; i++) if (highs[i] >= mid) reach.push(lows[i]);
        reach.sort((a, b) => b - a);
        const count = reach.length;
        const picked = reach.slice(0, need);
        let lift = 0;
        for (const low of picked) lift += Math.max(0, mid - low);
        const total = base + lift;
        if (count >= need && total <= budget) lo = mid;
        else hi = mid - 1;
    }
    return lo;
}
