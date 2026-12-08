class Solution {
    public long maxArrayValue(int[] nums) {
        long best = 0;
        long total = nums[nums.length - 1];
        for (int i = nums.length - 2; i >= 0; i--) {
            if (nums[i] <= total) {
                total += nums[i];
            } else {
                best = Math.max(best, total);
                total = nums[i];
            }
        }
        return Math.max(best, total);
    }
}
