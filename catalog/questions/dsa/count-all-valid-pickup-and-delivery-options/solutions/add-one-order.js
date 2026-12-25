/**
 * @param {number} n
 * @return {number}
 */
function countOrders(n) {
    const MOD = 1000000007;
    let ways = 1;
    for (let i = 1; i <= n; i++) {
        const events = 2 * i;
        const others = events - 1;
        // The new pickup and delivery take two of the places. Half of those picks have the pickup first.
        const pairs = (events * others) / 2;
        ways = (ways * pairs) % MOD;
    }
    return ways;
}
