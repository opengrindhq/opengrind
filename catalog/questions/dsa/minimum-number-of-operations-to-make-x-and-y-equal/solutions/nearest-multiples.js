/**
 * @param {number} x
 * @param {number} y
 * @return {number}
 */
function minimumOperationsToMakeEqual(x, y) {
    const memo = new Map();

    function fewest(value) {
        // Dividing never raises the value, so at or below y only adding 1 helps.
        if (value <= y) return y - value;
        if (memo.has(value)) return memo.get(value);
        let best = value - y;
        for (const d of [11, 5]) {
            const low = Math.floor(value / d);
            for (const target of [low, low + 1]) {
                if (target === 0) continue;
                const steps = Math.abs(value - target * d) + 1;
                best = Math.min(best, steps + fewest(target));
            }
        }
        memo.set(value, best);
        return best;
    }

    return fewest(x);
}
