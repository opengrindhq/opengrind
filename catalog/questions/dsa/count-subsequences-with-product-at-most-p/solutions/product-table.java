class Solution {
    public int countProductSubsequences(int[] nums, int p) {
        final long MOD = 1000000007L;
        long[] ways = new long[p + 1];
        ways[1] = 1;
        for (int x : nums) {
            if (x > p) continue;
            for (int v = p; v >= x; v--) {
                if (v % x == 0) {
                    ways[v] = (ways[v] + ways[v / x]) % MOD;
                }
            }
        }
        long total = 0;
        for (long w : ways) total = (total + w) % MOD;
        return (int) ((total - 1 + MOD) % MOD);
    }
}
