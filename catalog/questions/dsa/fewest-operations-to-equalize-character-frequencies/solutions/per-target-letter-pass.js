/**
 * @param {string} s
 * @return {number}
 */
function makeStringGood(s) {
    const n = s.length;
    const counts = new Array(26).fill(0);
    for (let i = 0; i < n; i++) counts[s.charCodeAt(i) - 97]++;
    const inf = 2 * n + 2;
    let best = inf;
    for (let f = 1; f <= n; f++) {
        // Cheapest cost so far with the last letter cleared or kept at f.
        let clearCost = 0, keepCost = inf, prev = 0;
        for (let i = 0; i < 26; i++) {
            const count = counts[i];
            const newClear = Math.min(clearCost, keepCost) + count;
            const fromClear = clearCost + Math.abs(count - f + Math.min(prev, Math.max(0, f - count)));
            const fromKeep = keepCost + Math.abs(count - f + Math.min(Math.max(0, prev - f), Math.max(0, f - count)));
            clearCost = newClear;
            keepCost = Math.min(fromClear, fromKeep);
            prev = count;
        }
        best = Math.min(best, clearCost, keepCost);
    }
    return best;
}
