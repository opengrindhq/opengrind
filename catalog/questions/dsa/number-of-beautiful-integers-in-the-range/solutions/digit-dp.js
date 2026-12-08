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
        const go = (pos, rem, balance, started, tight) => {
            if (pos === digits.length) {
                return started && balance === 0 && rem === 0 ? 1 : 0;
            }
            const key = [pos, rem, balance, started ? 1 : 0].join(',');
            if (!tight && memo.has(key)) return memo.get(key);
            const top = tight ? digits[pos] : 9;
            let total = 0;
            for (let d = 0; d <= top; d++) {
                const stillTight = tight && d === top;
                if (!started && d === 0) {
                    total += go(pos + 1, 0, 0, false, stillTight);
                } else {
                    const step = d % 2 === 0 ? 1 : -1;
                    total += go(pos + 1, (rem * 10 + d) % k, balance + step, true, stillTight);
                }
            }
            if (!tight) memo.set(key, total);
            return total;
        };
        return go(0, 0, 0, false, true);
    };
    return countUpTo(high) - countUpTo(low - 1);
}
