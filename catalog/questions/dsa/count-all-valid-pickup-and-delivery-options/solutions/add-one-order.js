/**
 * @param {number} n
 * @return {number}
 */
function countOrders(n) {
    const MOD = 1000000007;
    let ways = 1;
    for (let i = 1; i <= n; i++) {
        // The new pickup and delivery take two of the 2i positions, with the pickup first: i * (2i - 1) ways.
        ways = (ways * i * (2 * i - 1)) % MOD;
    }
    return ways;
}
