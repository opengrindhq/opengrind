/**
 * @param {number} n
 * @param {number} r
 * @param {number} p
 * @return {number}
 */
function binomialMod(n, r, p) {
    const mod = BigInt(p);
    const k = Math.min(r, n - r);
    let top = 1n, bottom = 1n;
    for (let i = 1; i <= k; i++) {
        const factor = BigInt(n - k + i);
        const product = top * factor;
        top = product % mod;
        bottom = bottom * BigInt(i) % mod;
    }
    // mod is prime, so bottom^(mod-2) undoes a multiplication by bottom.
    let inv = 1n, base = bottom;
    const copies = mod - 2n;
    let e = copies;
    while (e > 0n) {
        if (e % 2n === 1n) {
            const joined = inv * base;
            inv = joined % mod;
        }
        const square = base * base;
        base = square % mod;
        e /= 2n;
    }
    const undone = top * inv;
    return Number(undone % mod);
}
