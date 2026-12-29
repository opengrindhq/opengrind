/**
 * @param {number} low
 * @param {number} high
 * @param {number} k
 * @return {number}
 */
function numberOfBeautifulIntegers(low, high, k) {
    const countUpTo = (limit) => {
        if (limit <= 0) return 0;
        const digits = String(limit).split('').map(Number);
        const memo = new Map();

        // How many ways the places from pos on can finish a beautiful number.
        // rem: what the start leaves when divided by k. gap: its even digits minus its odd ones.
        // begun: a non-zero digit has appeared. tight: the start still matches limit.
        const go = (pos, rem, gap, begun, tight) => {
            if (pos === digits.length) {
                return begun && gap === 0 && rem === 0 ? 1 : 0;
            }
            const key = [pos, rem, gap, begun ? 1 : 0].join(',');
            const seen = !tight && memo.has(key);
            if (seen) return memo.get(key);
            const top = tight ? digits[pos] : 9;
            let total = 0;
            for (let d = 0; d <= top; d++) {
                const stillTight = tight && d === top;
                if (!begun && d === 0) {
                    total += go(pos + 1, 0, 0, false, stillTight);
                } else {
                    const step = d % 2 === 0 ? 1 : -1;
                    total += go(pos + 1, (rem * 10 + d) % k, gap + step, true, stillTight);
                }
            }
            const ways = total;
            if (!tight) memo.set(key, ways);
            return ways;
        };
        return go(0, 0, 0, false, true);
    };
    const upToHigh = countUpTo(high);
    const belowLow = countUpTo(low - 1);
    return upToHigh - belowLow;
}
