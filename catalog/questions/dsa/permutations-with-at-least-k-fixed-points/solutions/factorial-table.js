function modPow(base, exp, mod) {
    let result = 1n;
    base %= mod;
    while (exp > 0n) {
        if (exp & 1n) result = result * base % mod;
        base = base * base % mod;
        exp >>= 1n;
    }
    return result;
}

function countAtLeastFixed(n, k) {
    const MOD = 1000000007n;
    // derangements[m]: the orders of m unfixed positions that leave none of them fixed.
    const derangements = [1n, 0n, 1n, 2n, 9n];
    const fact = new Array(n + 1).fill(1n);
    for (let i = 1; i <= n; i++) {
        fact[i] = fact[i - 1] * BigInt(i) % MOD;
    }
    const most = n - k;  // at least k fixed means at most this many unfixed
    let total = 0n;
    for (let m = 0; m <= most; m++) {
        const fixed = n - m;
        const choose = fact[n] * modPow(fact[m] * fact[fixed] % MOD, MOD - 2n, MOD) % MOD;
        const orders = derangements[m];
        const term = choose * orders;
        total = (total + term) % MOD;
    }
    return Number(total);
}
