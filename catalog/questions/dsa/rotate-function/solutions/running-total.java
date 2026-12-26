class Solution {
    public long maxRotateFunction(int[] nums) {
        int n = nums.length;
        long total = 0, value = 0;
        for (int i = 0; i < n; i++) {
            total += nums[i];
            value += (long) i * nums[i];
        }
        long best = value;
        for (int k = 1; k < n; k++) {
            int last = n - k;  // the element at the end now, which moves to the front
            long moved = nums[last];
            // Count every element once more, then take away all n copies of the one that moves to index 0.
            value += total - n * moved;
            best = Math.max(best, value);
        }
        return best;
    }
}
