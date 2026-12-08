class Solution {
    public int countOfPairs(int[] nums) {
        final long MOD = 1_000_000_007L;
        long[] ways = new long[nums[0] + 1];
        Arrays.fill(ways, 1);
        for (int i = 1; i < nums.length; i++) {
            int rise = Math.max(0, nums[i] - nums[i - 1]);
            long[] running = new long[ways.length];
            long total = 0;
            for (int u = 0; u < ways.length; u++) {
                total = (total + ways[u]) % MOD;
                running[u] = total;
            }
            int last = ways.length - 1;
            long[] next = new long[nums[i] + 1];
            for (int v = 0; v <= nums[i]; v++) {
                int u = Math.min(v - rise, last);
                next[v] = u >= 0 ? running[u] : 0;
            }
            ways = next;
        }
        long sum = 0;
        for (long w : ways) sum = (sum + w) % MOD;
        return (int) sum;
    }
}
