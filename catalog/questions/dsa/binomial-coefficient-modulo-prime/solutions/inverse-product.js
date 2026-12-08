/**
 * @param {number} n
 * @param {number} r
 * @param {number} p
 * @return {number}
 */
function binomialMod(n, r, p) {
    const P = BigInt(p);
    const k = Math.min(r, n - r);
    let top = 1n, bottom = 1n;
    for (let i = 1; i <= k; i++) {
        top = top * BigInt(n - k + i) % P;
        bottom = bottom * BigInt(i) % P;
    }
    // P is prime, so bottom^(P-2) is the inverse of bottom.
    let inv = 1n, base = bottom, e = P - 2n;
    while (e > 0n) {
        if (e & 1n) inv = inv * base % P;
        base = base * base % P;
        e >>= 1n;
    }
    return Number(top * inv % P);
}
