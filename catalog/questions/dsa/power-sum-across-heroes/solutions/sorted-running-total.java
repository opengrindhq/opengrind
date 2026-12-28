class Solution {
    public int sumOfPower(int[] nums) {
        final long MOD = 1000000007L;
        int[] values = nums.clone();
        Arrays.sort(values);
        long total = 0;
        long running = 0;  // the weakest strength of every group of the heroes so far, added up
        for (long v : values) {
            long square = v * v % MOD;
            long weakestSum = (running + v) % MOD;  // v joins each of those groups, or stands alone
            long added = square * weakestSum % MOD;
            total = (total + added) % MOD;
            running = (2 * running + v) % MOD;
        }
        return (int) total;
    }
}
