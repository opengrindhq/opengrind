function countDigitTimes(low, high, digit, times) {
    const upToHigh = countUpTo(high, digit, times);
    const belowLow = countUpTo(low - 1, digit, times);
    return upToHigh - belowLow;
}

function countUpTo(limit, digit, times) {
    const s = String(limit);
    const memo = new Array(s.length * (times + 1) * 4).fill(-1);

    // How many ways the places from pos on can finish a matching number.
    // used: copies of digit so far. begun: a non-zero digit has appeared.
    // tight: the digits so far are still the same as limit's.
    const go = (pos, used, begun, tight) => {
        if (used > times) return 0;
        if (pos === s.length) return begun && used === times ? 1 : 0;
        const key = ((pos * (times + 1) + used) * 2 + (begun ? 1 : 0)) * 2 + (tight ? 1 : 0);
        if (memo[key] >= 0) return memo[key];
        const top = tight ? Number(s[pos]) : 9;
        let ways = 0;
        for (let d = 0; d <= top; d++) {
            // A 0 before the number has begun is not one of its digits, so it is never a copy.
            const nextBegun = begun || d > 0;
            const nextUsed = used + (d === digit && nextBegun ? 1 : 0);
            ways += go(pos + 1, nextUsed, nextBegun, tight && d === top);
        }
        memo[key] = ways;
        return ways;
    };

    return go(0, 0, false, true);
}
