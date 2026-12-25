class Solution {
    public int countProductSubsequences(int[] nums, int p) {
        final long MOD = 1000000007L;
        // ways[v] counts the subsequences so far with product v. The empty choice has product 1.
        long[] ways = new long[p + 1];
        ways[1] = 1;
        for (int x : nums) {
            if (x > p) continue;
            // Downward, so box v / x has not changed yet and x is used at most once.
            for (int v = p; v >= x; v--) {
                int remainder = v % x;
                if (remainder == 0) {
                    int before = v / x;
                    long without = ways[v];
                    long joined = ways[before];
                    ways[v] = (without + joined) % MOD;
                }
            }
        }
        long total = 0;
        for (long w : ways) total = (total + w) % MOD;
        return (int) ((total - 1 + MOD) % MOD);
    }
}
