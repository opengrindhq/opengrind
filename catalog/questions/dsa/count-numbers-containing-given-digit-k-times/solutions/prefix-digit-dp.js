function countDigitTimes(low, high, digit, times) {
    return countUpTo(high, digit, times) - countUpTo(low - 1, digit, times);
}

function countUpTo(n, digit, times) {
    const s = String(n);
    const memo = new Array((s.length + 1) * (times + 1) * 4).fill(-1);
    const go = (pos, seen, tight, started) => {
        if (seen > times) return 0;
        if (pos === s.length) return started && seen === times ? 1 : 0;
        const idx = ((pos * (times + 1) + seen) * 2 + (tight ? 1 : 0)) * 2 + (started ? 1 : 0);
        if (memo[idx] >= 0) return memo[idx];
        const limit = tight ? Number(s[pos]) : 9;
        let total = 0;
        for (let d = 0; d <= limit; d++) {
            const nextTight = tight && d === limit;
            if (!started && d === 0) total += go(pos + 1, seen, nextTight, false);
            else total += go(pos + 1, seen + (d === digit ? 1 : 0), nextTight, true);
        }
        memo[idx] = total;
        return total;
    };
    return go(0, 0, true, false);
}
