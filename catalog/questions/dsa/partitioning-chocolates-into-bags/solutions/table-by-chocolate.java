class Solution {
    public int countPartitions(int n, int k) {
        long MOD = 1000000007L;
        long[] start = new long[k + 1];
        start[0] = 1; // no chocolates: one way with no bags
        long[] prev = start;
        for (int i = 1; i <= n; i++) {
            long[] cur = new long[k + 1];
            for (int j = 1; j <= Math.min(i, k); j++) {
                long joined = j * prev[j]; // chocolate i joins one of the j bags
                long alone = prev[j - 1]; // chocolate i gets its own bag
                long ways = (joined + alone) % MOD;
                cur[j] = ways;
            }
            prev = cur;
        }
        return (int) prev[k];
    }
}
