/**
 * @param {number} x
 * @param {number} n
 * @param {number} m
 * @return {number}
 */
function modPow(x, n, m) {
    const mod = BigInt(m);
    const factor = BigInt(x);
    let result = 1n % mod;
    for (let used = 0; used < n; used++) {
        const product = result * factor;
        result = product % mod;
    }
    return Number(result);
}
