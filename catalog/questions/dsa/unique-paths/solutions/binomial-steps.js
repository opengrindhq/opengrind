/**
 * @param {number} m
 * @param {number} n
 * @return {number}
 */
function uniquePaths(m, n) {
    // Every route makes total moves, k of them along the shorter side: count the ways to place those k.
    const total = m + n - 2;
    const k = Math.min(m, n) - 1;
    let ways = 1;
    for (let i = 1; i <= k; i++) {
        const factor = total - k + i;
        // ways is a route count again after each pass, so the division is exact.
        ways = ways * factor / i;
    }
    return ways;
}
