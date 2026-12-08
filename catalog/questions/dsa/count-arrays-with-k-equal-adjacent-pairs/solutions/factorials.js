function countGoodArrays(n, m, k) {
    const MOD = 1000000007n;
    const modPow = (base, exp) => {
        let result = 1n;
        let b = BigInt(base) % MOD;
        let e = BigInt(exp);
        while (e > 0n) {
            if (e & 1n) result = result * b % MOD;
            b = b * b % MOD;
            e >>= 1n;
        }
        return result;
    };
    let top = 1n, bottom = 1n;
    for (let i = 2; i < n; i++) top = top * BigInt(i) % MOD;
    for (let i = 2; i <= k; i++) bottom = bottom * BigInt(i) % MOD;
    for (let i = 2; i <= n - 1 - k; i++) bottom = bottom * BigInt(i) % MOD;
    const ways = top * modPow(bottom, MOD - 2n) % MOD;
    const answer = ways * BigInt(m) % MOD * modPow(m - 1, n - 1 - k) % MOD;
    return Number(answer);
}
