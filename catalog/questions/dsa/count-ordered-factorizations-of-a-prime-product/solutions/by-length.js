function countFactorizations(nums) {
    const MOD = 1000000007n;
    const LIMIT = 1000;
    let total = 0;
    for (const a of nums) total += a;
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
    for (let i = 1; i <= LIMIT; i++) fact[i] = fact[i - 1] * BigInt(i) % MOD;
    const invFact = new Array(LIMIT + 1);
    invFact[LIMIT] = power(fact[LIMIT], MOD - 2n);
    for (let i = LIMIT; i > 0; i--) invFact[i - 1] = invFact[i] * BigInt(i) % MOD;
    const comb = (n, r) => {
        if (r < 0 || r > n) return 0n;
        return fact[n] * invFact[r] % MOD * invFact[n - r] % MOD;
    };
    const ways = new Array(total + 1).fill(0n);
    for (let m = 1; m <= total; m++) {
        let w = 1n;
        for (const a of nums) w = w * comb(a + m - 1, m - 1) % MOD;
        ways[m] = w;
    }
    let result = 0n;
    for (let k = 1; k <= total; k++) {
        for (let j = 0; j <= k; j++) {
            const term = comb(k, j) * ways[k - j] % MOD;
            result = j % 2 ? result - term : result + term;
        }
    }
    result %= MOD;
    if (result < 0n) result += MOD;
    return Number(result);
}
