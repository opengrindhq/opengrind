class Solution {
    public int countLineups(int n, int k) {
        final long MOD = 1000000007L;
        // ways[seen]: lineups of the sticks so far in which `seen` sticks are seen
        long[] ways = {1}; // no sticks: one empty lineup, nothing seen
        for (int size = 1; size <= n; size++) {
            long places = size - 1; // places behind another stick for the new, shortest one
            long[] next = new long[size + 1];
            for (int seen = 1; seen <= size; seen++) {
                long first = ways[seen - 1]; // the new stick stands first, so one more is seen
                long same = seen < ways.length ? ways[seen] : 0;
                long behind = same * places; // it stands behind another stick, so nothing changes
                next[seen] = (first + behind) % MOD;
            }
            ways = next;
        }
        return (int) ways[k];
    }
}
