/**
 * @param {number} x
 * @param {number} n
 * @param {number} m
 * @return {number}
 */
function modPow(x, n, m) {
    const mod = BigInt(m);
    let result = 1n % mod;
    let base = BigInt(x) % mod;
    while (n > 0) {
        if (n & 1) {
            const product = result * base;
            result = product % mod;
        }
        const square = base * base;
        base = square % mod;
        n >>= 1;
    }
    return Number(result);
}
