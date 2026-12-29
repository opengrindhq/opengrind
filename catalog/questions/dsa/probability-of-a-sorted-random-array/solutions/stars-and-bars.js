const MOD = 1000000007n;

function power(base, exp) {
    let result = 1n;
    base %= MOD;
    while (exp > 0n) {
        if (exp & 1n) result = result * base % MOD;
        base = base * base % MOD;
        exp >>= 1n;
    }
    return result;
}

function sortedChances(nValues, mValues) {
    const answers = [];
    for (let t = 0; t < nValues.length; t++) {
        const n = BigInt(nValues[t]), m = BigInt(mValues[t]);
        // Sorted arrays of n values below m are rows of n stars and m - 1 bars: C(n + m - 1, n) of them.
        let ways = 1n;
        for (let i = 1n; i <= n; i++) {
            const places = m - 1n + i;  // where star i can go; each longer row is then made i times
            ways = ways * places % MOD * power(i, MOD - 2n) % MOD;
        }
        const total = power(m, n);
        answers.push(Number(ways * power(total, MOD - 2n) % MOD));
    }
    return answers;
}
