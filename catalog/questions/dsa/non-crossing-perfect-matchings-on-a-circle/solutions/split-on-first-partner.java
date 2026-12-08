class Solution {
    public int countNonCrossingMatchings(int n) {
        long MOD = 1000000007L;
        int m = n / 2;
        long[] ways = new long[m + 1];
        ways[0] = 1;
        for (int pairs = 1; pairs <= m; pairs++) {
            long total = 0;
            for (int k = 0; k < pairs; k++) {
                total = (total + ways[k] * ways[pairs - 1 - k]) % MOD;
            }
            ways[pairs] = total;
        }
        return (int) ways[m];
    }
}
