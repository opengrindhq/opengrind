function countSequences(length, values, changes) {
    const MOD = 998244353n;
    const later = length - 1;
    if (changes > later) return 0;
    let top = 1n, bottom = 1n;
    for (let i = 0; i < changes; i++) {
        top = top * BigInt(later - i) % MOD;
        bottom = bottom * BigInt(i + 1) % MOD;
    }
    const chosen = top * modPow(bottom, MOD - 2n, MOD) % MOD;
    const result = chosen * (BigInt(values) % MOD) % MOD;
    return Number(result * modPow(BigInt(values - 1), BigInt(changes), MOD) % MOD);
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
