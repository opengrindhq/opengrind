function powerThenDivide(a, b, c, m) {
    if (m === 1) return 0;
    // BigInt keeps products near 10^18 exact.
    const mod = BigInt(m);
    let result = 1n, base = BigInt(a) % mod, e = BigInt(b);
    while (e > 0n) {
        if (e & 1n) result = result * base % mod;
        base = base * base % mod;
        e >>= 1n;
    }
    // Extended Euclid on (m, c): the tracked coefficient for c ends up as its inverse modulo m.
    let r0 = mod, r1 = BigInt(c) % mod, t0 = 0n, t1 = 1n;
    while (r1 !== 0n) {
        const q = r0 / r1;
        [r0, r1] = [r1, r0 - q * r1];
        [t0, t1] = [t1, t0 - q * t1];
    }
    const inv = ((t0 % mod) + mod) % mod;
    return Number(result * inv % mod);
}
