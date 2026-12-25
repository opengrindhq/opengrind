class Solution {
    public int kInversePairs(int n, int k) {
        final long MOD = 1_000_000_007L;
        // ways[j] is how many arrangements of the numbers so far have j inverse pairs.
        // The number 1 alone has one arrangement, with no pairs.
        long[] single = new long[k + 1];
        single[0] = 1;
        long[] ways = single;
        for (int size = 2; size <= n; size++) {
            long[] old = ways;
            ways = new long[k + 1];
            // The number `size` is the largest so far. It makes a pair with each number after it: 0 to `most` of them.
            int most = size - 1;
            for (int j = 0; j <= k; j++) {
                int low = Math.max(0, j - most);
                long total = 0;
                for (int before = low; before <= j; before++) {
                    total += old[before];
                }
                ways[j] = total % MOD;
            }
        }
        return (int) ways[k];
    }
}
