/**
 * @param {number[][]} ranges
 * @return {number}
 */
function countWays(ranges) {
    const MOD = 1000000007;
    const ordered = [...ranges].sort((x, y) => x[0] - y[0]);
    let ways = 1;
    let reach = -1;  // the largest end seen in the current cluster
    for (const [start, end] of ordered) {
        if (start > reach) {
            ways = (ways * 2) % MOD;
        }
        reach = Math.max(reach, end);
    }
    return ways;
}
