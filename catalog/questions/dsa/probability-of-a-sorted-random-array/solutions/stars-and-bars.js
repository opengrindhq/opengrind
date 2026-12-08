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
        let ways = 1n;
        for (let i = 1n; i <= n; i++) {
            ways = ways * ((m - 1n + i) % MOD) % MOD * power(i, MOD - 2n) % MOD;
        }
        const total = power(m, n);
        answers.push(Number(ways * power(total, MOD - 2n) % MOD));
    }
    return answers;
}
