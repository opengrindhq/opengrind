function countSequences(length, values, changes) {
    const MOD = 998244353n;
    const later = length - 1;
    if (changes > later) return 0;
    let top = 1n, bottom = 1n;
    for (let i = 0; i < changes; i++) {
        const free = BigInt(later - i); // positions the next change can still go to
        top = top * free % MOD;
        const repeats = BigInt(i + 1);
        bottom = bottom * repeats % MOD;
    }
    // Dividing by bottom, done as a multiplication because these are remainders.
    const chosen = top * modPow(bottom, MOD - 2n, MOD) % MOD;
    const fills = BigInt(values) * modPow(BigInt(values - 1), BigInt(changes), MOD) % MOD;
    const total = chosen * fills % MOD;
    return Number(total);
}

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
