/**
 * @param {number} primeFactors
 * @return {number}
 */
function maxNiceDivisors(primeFactors) {
    const mod = 1000000007n;
    const k = primeFactors;
    if (k <= 3) return k;
    // The exponent for the groups of threes, and the factor from a leftover one or two.
    let e, factor;
    if (k % 3 === 0) {
        e = Math.floor(k / 3);
        factor = 1n;
    } else if (k % 3 === 1) {
        e = Math.floor((k - 4) / 3);
        factor = 4n;
    } else {
        e = Math.floor(k / 3);
        factor = 2n;
    }
    let result = 1n, base = 3n, exp = BigInt(e);
    while (exp > 0n) {
        if (exp & 1n) result = result * base % mod;
        base = base * base % mod;
        exp >>= 1n;
    }
    return Number(factor * result % mod);
}
