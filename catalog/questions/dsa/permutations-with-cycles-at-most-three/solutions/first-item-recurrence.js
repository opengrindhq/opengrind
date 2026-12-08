/**
 * @param {number} n
 * @return {number}
 */
function countPermutations(n) {
    const MOD = 1000000007n;
    const dp = new Array(n + 1).fill(0n);
    dp[0] = 1n;
    for (let i = 1; i <= n; i++) {
        let total = dp[i - 1];
        if (i >= 2) total = (total + BigInt(i - 1) * dp[i - 2]) % MOD;
        if (i >= 3) total = (total + BigInt((i - 1) * (i - 2)) * dp[i - 3]) % MOD;
        dp[i] = total;
    }
    return Number(dp[n]);
}
