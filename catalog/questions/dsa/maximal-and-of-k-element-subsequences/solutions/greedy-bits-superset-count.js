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
        const cand = ans | (1 << b); // the bits kept so far, plus this one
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
    // Picks of k out of m: the picks in order, divided by the orders of one pick.
    let num = 1n, den = 1n;
    for (let i = 0; i < k; i++) {
        const left = m - i; // values still free for the next place
        num = num * BigInt(left) % MOD;
        den = den * BigInt(i + 1) % MOD;
    }
    const count = num * power(den, MOD - 2n) % MOD;
    return [ans, Number(count)];
}
