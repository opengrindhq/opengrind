function modPow(b, e, mod) {
    let r = 1n;
    b %= mod;
    while (e > 0n) {
        if (e & 1n) r = r * b % mod;
        b = b * b % mod;
        e >>= 1n;
    }
    return r;
}

/**
 * @param {string} s
 * @return {number}
 */
function countGoodSubsequences(s) {
    const MOD = 1000000007n;
    const n = s.length;
    const counts = new Array(26).fill(0);
    for (const ch of s) counts[ch.charCodeAt(0) - 97]++;
    let m = 0;
    for (const c of counts) m = Math.max(m, c);
    const fact = new Array(n + 1).fill(1n);
    const inv = new Array(n + 1).fill(1n);
    const prod = new Array(m + 1).fill(1n);
    for (let i = 1; i <= n; i++) fact[i] = fact[i - 1] * BigInt(i) % MOD;
    inv[n] = modPow(fact[n], MOD - 2n, MOD);
    for (let i = n; i > 0; i--) inv[i - 1] = inv[i] * BigInt(i) % MOD;
    for (const c of counts) {
        for (let f = 1; f <= c; f++) {
            const binom = fact[c] * inv[f] % MOD * inv[c - f] % MOD;
            const ways = 1n + binom;
            prod[f] = prod[f] * ways % MOD;
        }
    }
    let total = 0n;
    for (let f = 1; f <= m; f++) {
        const good = prod[f] - 1n;
        total = (total + good + MOD) % MOD;
    }
    return Number(total);
}
