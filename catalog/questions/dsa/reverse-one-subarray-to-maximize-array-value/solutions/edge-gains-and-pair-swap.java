class Solution {
    public long maxValueAfterReverse(int[] nums) {
        int n = nums.length;
        long base = 0;
        for (int i = 0; i + 1 < n; i++) base += Math.abs((long) nums[i] - nums[i + 1]);
        long gain = 0;
        for (int i = 0; i + 1 < n; i++) {
            gain = Math.max(gain, Math.abs((long) nums[0] - nums[i + 1]) - Math.abs((long) nums[i] - nums[i + 1]));
            gain = Math.max(gain, Math.abs((long) nums[n - 1] - nums[i]) - Math.abs((long) nums[i] - nums[i + 1]));
        }
        long low = Long.MAX_VALUE, high = Long.MIN_VALUE;
        for (int i = 0; i + 1 < n; i++) {
            low = Math.min(low, Math.max(nums[i], nums[i + 1]));
            high = Math.max(high, Math.min(nums[i], nums[i + 1]));
        }
        gain = Math.max(gain, 2 * (high - low));
        return base + gain;
    }
}
