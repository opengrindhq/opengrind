class Solution {
    public int uniquePaths(int m, int n) {
        // Every route has the same number of downs and rights, so count the ways to order those moves.
        long total = m + n - 2;
        long k = Math.min(m, n) - 1;
        long ways = 1;
        for (long i = 1; i <= k; i++) {
            // Each step is a whole number, so the division is exact.
            ways = ways * (total - k + i) / i;
        }
        return (int) ways;
    }
}
