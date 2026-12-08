class Solution {
    public int maxSumMinProduct(int[] nums) {
        final long MOD = 1_000_000_007L;
        int n = nums.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];

        int[] left = new int[n];
        int[] right = new int[n];
        int[] pending = new int[n];
        int top = 0;
        for (int i = 0; i < n; i++) {
            while (top > 0 && nums[pending[top - 1]] >= nums[i]) top--;
            left[i] = top > 0 ? pending[top - 1] + 1 : 0;
            pending[top++] = i;
        }

        top = 0;
        for (int i = n - 1; i >= 0; i--) {
            while (top > 0 && nums[pending[top - 1]] >= nums[i]) top--;
            right[i] = top > 0 ? pending[top - 1] - 1 : n - 1;
            pending[top++] = i;
        }

        long best = 0;
        for (int i = 0; i < n; i++) {
            long spanSum = prefix[right[i] + 1] - prefix[left[i]];
            best = Math.max(best, (long) nums[i] * spanSum);
        }
        return (int) (best % MOD);
    }
}
