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
    const most = n - k;  // at least k fixed means at most this many unfixed
    let total = 0n;
    for (let m = 0; m <= most; m++) {
        let falling = 1n;
        let fact = 1n;
        for (let i = 0; i < m; i++) {
            falling = falling * (BigInt(n - i) % MOD) % MOD;
            fact *= BigInt(i + 1);
        }
        const choose = falling * modPow(fact % MOD, MOD - 2n, MOD) % MOD;
        const orders = derangements[m];
        const term = choose * orders;
        total = (total + term) % MOD;
    }
    return Number(total);
}
