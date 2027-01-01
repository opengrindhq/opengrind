function countMultisets(n, k) {
    const MOD = 1000000007n;
    let num = 1, den = 1;
    for (let i = 1; i <= k; i++) {
        const places = n + i;
        num = (num * places) % 1000000007;
        den = (den * i) % 1000000007;
    }
    let inv = 1n, base = BigInt(den), e = MOD - 2n;
    while (e > 0n) {
        if (e & 1n) inv = (inv * base) % MOD;
        base = (base * base) % MOD;
        e >>= 1n;
    }
    const total = (BigInt(num) * inv) % MOD;
    return Number((total - 1n + MOD) % MOD);
}
