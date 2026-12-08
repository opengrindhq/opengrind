class Solution {
    public int sumOfPower(int[] nums) {
        final long MOD = 1000000007L;
        long[] values = new long[nums.length];
        for (int i = 0; i < nums.length; i++) values[i] = nums[i];
        Arrays.sort(values);
        long total = 0;
        long running = 0;  // weaker heroes' strengths, weighted by 2 to the power of the gap
        for (long v : values) {
            long square = v % MOD * (v % MOD) % MOD;
            total = (total + square * ((v + running) % MOD)) % MOD;
            running = (2 * running + v) % MOD;
        }
        return (int) total;
    }
}
