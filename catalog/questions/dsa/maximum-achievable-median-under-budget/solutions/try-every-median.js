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
    const top = highs.reduce((a, b) => Math.max(a, b), 0);
    for (let median = top; median >= 1; median--) {
        const reach = [];
        for (let i = 0; i < n; i++) if (highs[i] >= median) reach.push(lows[i]);
        reach.sort((a, b) => b - a);
        const count = reach.length;
        const picked = reach.slice(0, need);
        let lift = 0;
        for (const low of picked) lift += Math.max(0, median - low);
        const total = base + lift;
        if (count >= need && total <= budget) return median;
    }
    return 1;
}
