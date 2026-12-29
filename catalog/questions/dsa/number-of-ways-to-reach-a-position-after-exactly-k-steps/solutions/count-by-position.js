/**
 * @param {number} startPos
 * @param {number} endPos
 * @param {number} k
 * @return {number}
 */
function numberOfWays(startPos, endPos, k) {
    const MOD = 1000000007;
    // Column k is the start, so the columns cover every position k steps can reach.
    const target = k + endPos - startPos;
    if (target < 0 || target > 2 * k) return 0;
    const ways = Array.from({ length: k + 1 }, () => new Array(2 * k + 1).fill(0));
    ways[0][k] = 1;
    for (let taken = 1; taken <= k; taken++) {
        const before = ways[taken - 1];
        const now = ways[taken];
        for (let spot = k - taken + 1; spot < k + taken; spot += 2) {
            now[spot - 1] = (now[spot - 1] + before[spot]) % MOD;
            now[spot + 1] = (now[spot + 1] + before[spot]) % MOD;
        }
    }
    return ways[k][target];
}
