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
        const walk = value - y;
        let best = walk;
        for (const d of [11, 5]) {
            const low = Math.floor(value / d);
            for (const target of [low, low + 1]) {
                if (target === 0) continue;
                const multiple = target * d;
                const steps = Math.abs(value - multiple);
                const reach = steps + 1; // walk to the multiple, then divide
                const after = fewest(target);
                const total = reach + after;
                best = Math.min(best, total);
            }
        }
        memo.set(value, best);
        return best;
    }

    return fewest(x);
}
