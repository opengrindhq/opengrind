class Solution {
    public int countPermutations(int n) {
        long MOD = 1000000007L;
        long[] dp = new long[n + 1];
        dp[0] = 1;
        for (int i = 1; i <= n; i++) {
            long total = dp[i - 1];
            if (i >= 2) total = (total + (long) (i - 1) * dp[i - 2]) % MOD;
            if (i >= 3) {
                long coef = ((long) (i - 1) * (i - 2)) % MOD;
                total = (total + coef * dp[i - 3]) % MOD;
            }
            dp[i] = total;
        }
        return (int) dp[n];
    }
}
