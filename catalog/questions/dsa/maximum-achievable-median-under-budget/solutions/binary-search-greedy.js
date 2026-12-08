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
    const feasible = (v) => {
        const eligible = [];
        for (let i = 0; i < n; i++) if (highs[i] >= v) eligible.push(lows[i]);
        if (eligible.length < need) return false;
        eligible.sort((a, b) => b - a);
        let extra = 0;
        for (let i = 0; i < need; i++) extra += Math.max(0, v - eligible[i]);
        return base + extra <= budget;
    };
    let lo = 1;
    let hi = highs.reduce((a, b) => Math.max(a, b), 0);
    while (lo < hi) {
        const mid = Math.floor((lo + hi + 1) / 2);
        if (feasible(mid)) lo = mid;
        else hi = mid - 1;
    }
    return lo;
}
