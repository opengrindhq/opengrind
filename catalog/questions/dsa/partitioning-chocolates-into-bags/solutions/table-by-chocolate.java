class Solution {
    public int countPartitions(int n, int k) {
        long MOD = 1000000007L;
        long[] prev = new long[k + 1];
        prev[0] = 1;
        for (int i = 1; i <= n; i++) {
            long[] cur = new long[k + 1];
            for (int j = 1; j <= Math.min(i, k); j++) {
                cur[j] = (j * prev[j] + prev[j - 1]) % MOD;
            }
            prev = cur;
        }
        return (int) prev[k];
    }
}
