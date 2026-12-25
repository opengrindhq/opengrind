class Solution {
    private static final long MOD = 1000000007L;

    public int fibRangeSum(int n, int m) {
        long a = 0, b = 1;
        long total = 0;
        for (int i = 0; i <= m; i++) {
            if (i >= n) {
                total = (total + a) % MOD;
            }
            long next = (a + b) % MOD;
            a = b;
            b = next;
        }
        return (int) total;
    }
}
