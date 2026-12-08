class Solution {
    public long predecessorSum(int[] nums) {
        int target = nums[nums.length - 1];
        long total = 0;
        for (int x : nums) {
            if (x < target) total += x;
        }
        return total;
    }
}
