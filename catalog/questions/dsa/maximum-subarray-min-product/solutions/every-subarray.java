class Solution {
    public int maxSumMinProduct(int[] nums) {
        final long MOD = 1_000_000_007L;
        int n = nums.length;
        long best = 0;
        for (int start = 0; start < n; start++) {
            long smallest = nums[start];
            long total = 0;
            for (int end = start; end < n; end++) {
                smallest = Math.min(smallest, nums[end]);
                total += nums[end];
                long product = smallest * total;
                best = Math.max(best, product);
            }
        }
        return (int) (best % MOD);
    }
}
