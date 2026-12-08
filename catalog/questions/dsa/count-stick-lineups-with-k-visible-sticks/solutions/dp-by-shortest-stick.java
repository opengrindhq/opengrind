class Solution {
    public int countLineups(int n, int k) {
        final long MOD = 1000000007L;
        long[] ways = {1};
        for (int size = 1; size <= n; size++) {
            long[] next = new long[size + 1];
            for (int seen = 1; seen <= size; seen++) {
                long behind = seen < ways.length ? ways[seen] * (size - 1) : 0;
                next[seen] = (ways[seen - 1] + behind) % MOD;
            }
            ways = next;
        }
        return (int) ways[k];
    }
}
