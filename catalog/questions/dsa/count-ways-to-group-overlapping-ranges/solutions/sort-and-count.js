/**
 * @param {number[][]} ranges
 * @return {number}
 */
function countWays(ranges) {
    const MOD = 1000000007;
    const sorted = [...ranges].sort((x, y) => x[0] - y[0]);
    let ways = 1, reach = -1;
    for (const [start, end] of sorted) {
        if (start > reach) {
            ways = (ways * 2) % MOD;
        }
        reach = Math.max(reach, end);
    }
    return ways;
}
