/**
 * @param {number} p
 * @return {number}
 */
function minNonZeroProduct(p) {
    // BigInt keeps the products exact.
    const MOD = 1000000007n;
    const largest = (1n << BigInt(p)) - 1n;
    let product = largest % MOD;
    // Each value below 2^(p-1) pairs with the value whose digits are all opposite to its own.
    for (let value = 1n; value < (1n << BigInt(p - 1)); value++) {
        const partner = largest - value;
        const unchanged = value * partner;
        // Swaps inside the pair keep its sum, so it can become 1 and everything else.
        const low = 1n, high = value + partner - 1n;
        const lopsided = low * high;
        const smaller = unchanged < lopsided ? unchanged : lopsided;
        product = (product * smaller) % MOD;
    }
    return Number(product);
}
