class Solution {
    public int sumSubseqWidths(int[] nums) {
        final long MOD = 1_000_000_007L;
        Arrays.sort(nums);
        int n = nums.length;
        long[] power = new long[n];
        power[0] = 1;
        for (int i = 1; i < n; i++) power[i] = power[i - 1] * 2 % MOD;
        long total = 0;
        for (int i = 0; i < n; i++) {
            long ways = (power[i] - power[n - 1 - i] + MOD) % MOD;
            total = (total + nums[i] * ways) % MOD;
        }
        return (int) total;
    }
}
