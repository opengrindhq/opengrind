class Solution {
    public int countNonCrossingMatchings(int n) {
        long MOD = 1000000007L;
        int m = n / 2;
        long[] ways = new long[m + 1];
        ways[0] = 1; // no points: one way, tie nothing
        for (int pairs = 1; pairs <= m; pairs++) {
            long total = 0;
            for (int k = 0; k < pairs; k++) {
                int inside = k; // ropes between point 0 and its partner, 2k + 1
                int outside = pairs - 1 - k; // ropes on the other side
                long product = ways[inside] * ways[outside];
                total = (total + product) % MOD;
            }
            ways[pairs] = total;
        }
        return (int) ways[m];
    }
}
