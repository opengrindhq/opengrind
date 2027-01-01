function countFactorizations(nums) {
    const MOD = 1000000007n;
    let total = 0;
    for (const a of nums) total += a;
    // The largest top number is an exponent plus a length, and neither is above total.
    const limit = 2 * total;
    const power = (b, e) => {
        let r = 1n;
        b %= MOD;
        while (e > 0n) {
            if (e & 1n) r = r * b % MOD;
            b = b * b % MOD;
            e >>= 1n;
        }
        return r;
    };
    const fact = [1n];
    for (let i = 1; i <= limit; i++) fact[i] = fact[i - 1] * BigInt(i) % MOD;
    const invFact = new Array(limit + 1);
    invFact[limit] = power(fact[limit], MOD - 2n);
    for (let i = limit; i > 0; i--) invFact[i - 1] = invFact[i] * BigInt(i) % MOD;
    const comb = (n, r) => {
        if (r < 0 || r > n) return 0n;
        return fact[n] * invFact[r] % MOD * invFact[n - r] % MOD;
    };
    const ways = new Array(total + 1).fill(0n);
    for (let m = 1; m <= total; m++) {
        let w = 1n;
        for (const a of nums) {
            // The copies and the dividers stand in a row: choose which spots hold the dividers.
            const dividers = m - 1;
            const spots = a + dividers;
            const splits = comb(spots, dividers);
            w = w * splits % MOD;
        }
        ways[m] = w;
    }
    let result = 0n;
    for (let k = 1; k <= total; k++) {
        // Inclusion-exclusion: j of the k numbers are set to 1. exact ends as the sequences with no 1.
        let exact = 0n;
        for (let j = 0; j <= k; j++) {
            const free = k - j;
            const pick = comb(k, j);
            const term = pick * ways[free] % MOD;
            exact = j % 2 ? exact - term : exact + term;
        }
        result += exact;
    }
    result %= MOD;
    if (result < 0n) result += MOD;
    return Number(result);
}
