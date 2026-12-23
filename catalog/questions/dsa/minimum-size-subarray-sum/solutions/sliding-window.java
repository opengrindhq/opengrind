class Solution {
    public int minSubArrayLen(int target, int[] nums) {
        int best = nums.length + 1;
        int left = 0;
        long total = 0;
        for (int right = 0; right < nums.length; right++) {
            int value = nums[right];
            total += value;
            while (total >= target) {
                int length = right - left + 1;
                best = Math.min(best, length);
                int dropped = nums[left];
                left++;
                total -= dropped;
            }
        }
        return best <= nums.length ? best : 0;
    }
}
