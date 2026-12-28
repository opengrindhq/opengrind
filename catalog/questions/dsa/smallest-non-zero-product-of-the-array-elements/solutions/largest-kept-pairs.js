/**
 * @param {number} p
 * @return {number}
 */
function minNonZeroProduct(p) {
    // BigInt keeps the products exact: a plain number loses digits past about 9 * 10^15.
    const MOD = 1000000007n;
    const largest = (1n << BigInt(p)) - 1n;
    // The largest value stays. Each of the 2^(p-1) - 1 pairs of opposite values becomes 1 and largest - 1.
    const pairs = (1n << BigInt(p - 1)) - 1n;
    let base = (largest - 1n) % MOD, result = 1n, left = pairs;
    while (left > 0n) {
        if (left % 2n === 1n) result = (result * base) % MOD;
        base = (base * base) % MOD;
        left /= 2n;
    }
    const answer = ((largest % MOD) * result) % MOD;
    return Number(answer);
}
