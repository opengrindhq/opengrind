class Solution {
    public int sumSubseqWidths(int[] nums) {
        final long MOD = 1_000_000_007L;
        Arrays.sort(nums);
        int n = nums.length;
        long[] power = new long[n];
        power[0] = 1;
        for (int k = 1; k < n; k++) power[k] = power[k - 1] * 2 % MOD;
        long total = 0;
        for (int i = 0; i < n; i++) {
            long largestIn = power[i]; // the i values before it are each in or out
            long smallestIn = power[n - 1 - i]; // so are the values after it
            // Adding MOD keeps the difference from going below zero.
            long added = nums[i] * ((largestIn - smallestIn + MOD) % MOD);
            total = (total + added) % MOD;
        }
        return (int) total;
    }
}
