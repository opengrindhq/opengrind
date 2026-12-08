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

function maxAndCount(nums, k) {
    let ans = 0;
    for (let b = 30; b >= 0; b--) {
        const cand = ans | (1 << b);
        let cnt = 0;
        for (const x of nums) {
            if ((x & cand) === cand) cnt++;
        }
        if (cnt >= k) ans = cand;
    }
    let m = 0;
    for (const x of nums) {
        if ((x & ans) === ans) m++;
    }
    let num = 1n, den = 1n;
    for (let i = 0; i < k; i++) {
        num = num * BigInt(m - i) % MOD;
        den = den * BigInt(i + 1) % MOD;
    }
    const count = num * power(den, MOD - 2n) % MOD;
    return [ans, Number(count)];
}
