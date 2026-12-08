/**
 * @param {number} m
 * @param {number} n
 * @return {number}
 */
function uniquePaths(m, n) {
    // Every route has the same number of downs and rights, so count the ways to order those moves.
    const total = m + n - 2;
    const k = Math.min(m, n) - 1;
    let ways = 1;
    for (let i = 1; i <= k; i++) {
        // Each step is a whole number, so the division is exact.
        ways = ways * (total - k + i) / i;
    }
    return ways;
}
