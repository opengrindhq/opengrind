class Solution {
    public int countPartitions(int[] nums, int k) {
        final long MOD = 1_000_000_007L;
        long total = 0;
        for (int v : nums) total += v;
        if (total < 2L * k) return 0;
        // small[s] counts the groups of small elements (each below k) whose sum is exactly s.
        long[] small = new long[k];
        small[0] = 1;
        for (int v : nums) {
            if (v >= k) continue;
            for (int s = k - 1; s >= v; s--) small[s] = (small[s] + small[s - v]) % MOD;
        }
        // A failing group sums to less than k, so it holds only small elements.
        long bad = 0;
        for (long c : small) bad = (bad + c) % MOD;
        long all = 1;
        for (int i = 0; i < nums.length; i++) all = all * 2 % MOD;
        return (int) (((all - 2 * bad) % MOD + MOD) % MOD);
    }
}
