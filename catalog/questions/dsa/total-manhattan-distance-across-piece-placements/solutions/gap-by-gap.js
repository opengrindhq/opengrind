/**
 * @param {number} m
 * @param {number} n
 * @param {number} k
 * @return {number}
 */
function distanceSum(m, n, k) {
    const MOD = 1000000007n;
    let pairTotal = 0;
    for (let rowGap = 1; rowGap < m; rowGap++) {
        const rowPairs = m - rowGap; // pairs of rows this far apart
        const cellPairs = rowPairs * n * n; // any column at each end
        const adds = rowGap * cellPairs;
        pairTotal += adds;
    }
    for (let columnGap = 1; columnGap < n; columnGap++) {
        const columnPairs = n - columnGap; // pairs of columns this far apart
        const cellPairs = columnPairs * m * m; // any row at each end
        const adds = columnGap * cellPairs;
        pairTotal += adds;
    }

    // Two pieces sit on a pair of cells. The rest go on the free cells: C(free, rest) ways.
    const free = m * n - 2, rest = k - 2;
    let top = 1n, bottom = 1n;
    for (let i = 0; i < rest; i++) {
        top = (top * BigInt(free - i)) % MOD;
        bottom = (bottom * BigInt(i + 1)) % MOD;
    }
    const ways = (top * power(bottom, MOD - 2n, MOD)) % MOD;
    return Number(((BigInt(pairTotal) % MOD) * ways) % MOD);
}

function power(base, exponent, mod) {
    let result = 1n;
    while (exponent > 0n) {
        if (exponent & 1n) result = (result * base) % mod;
        base = (base * base) % mod;
        exponent >>= 1n;
    }
    return result;
}
