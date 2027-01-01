function countPositiveSubsets(nums, k) {
    const MOD = 1000000007n;
    const n = nums.length;
    let pos = 0, neg = 0;
    for (const x of nums) {
        if (x > 0) pos++;
        else if (x < 0) neg++;
    }
    const fact = new Array(n + 1);
    const inv = new Array(n + 1);
    fact[0] = 1n;
    for (let i = 1; i <= n; i++) fact[i] = fact[i - 1] * BigInt(i) % MOD;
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
    // inv[i] undoes multiplying by i!, so it stands in for dividing by i!.
    inv[n] = power(fact[n], MOD - 2n);
    for (let i = n; i > 0; i--) inv[i - 1] = inv[i] * BigInt(i) % MOD;
    const comb = (a, b) => {
        if (b < 0 || b > a) return 0n;
        return fact[a] * inv[b] % MOD * inv[a - b] % MOD;
    };
    let total = 0n;
    for (let j = 0; j <= Math.min(neg, k); j += 2) {
        const need = k - j;
        const negWays = comb(neg, j);
        const posWays = comb(pos, need);
        const ways = negWays * posWays % MOD;
        total = (total + ways) % MOD;
    }
    return Number(total);
}
