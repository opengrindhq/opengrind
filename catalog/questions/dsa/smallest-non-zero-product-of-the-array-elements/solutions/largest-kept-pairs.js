/**
 * @param {number} p
 * @return {number}
 */
function minNonZeroProduct(p) {
    // BigInt keeps the products exact: values up to 2^60 do not fit in a double.
    const MOD = 1000000007n;
    const largest = (1n << BigInt(p)) - 1n;
    const pairs = (1n << BigInt(p - 1)) - 1n;
    let base = (largest - 1n) % MOD, result = 1n;
    for (let e = pairs; e > 0n; e >>= 1n) {
        if (e & 1n) result = (result * base) % MOD;
        base = (base * base) % MOD;
    }
    return Number((largest % MOD) * result % MOD);
}
