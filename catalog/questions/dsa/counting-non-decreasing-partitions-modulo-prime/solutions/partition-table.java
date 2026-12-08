class Solution {
    public int countPartitions(int n, int k) {
        final long MOD = 1000000007L;
        long[][] table = new long[n + 1][k + 1];
        table[0][0] = 1;
        for (int i = 1; i <= n; i++) {
            for (int j = 1; j <= Math.min(i, k); j++) {
                table[i][j] = (table[i - 1][j - 1] + table[i - j][j]) % MOD;
            }
        }
        return (int) table[n][k];
    }
}
