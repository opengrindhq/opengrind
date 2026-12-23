class Solution {
    public int countSubsets(int[] arr, int k) {
        final long MOD = 1000000007L;
        long[] ways = new long[k + 1];
        ways[0] = 1; // the empty choice makes 0
        for (int value : arr) {
            // Walk the totals downwards, so each position is used at most once.
            for (int total = k; total >= value; total--) {
                int rest = total - value;
                long skip = ways[total]; // the subsets without this value
                long take = ways[rest]; // the subsets with it
                ways[total] = (skip + take) % MOD;
            }
        }
        return (int) ways[k];
    }
}
