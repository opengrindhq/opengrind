class Solution {
    public int largestPerimeter(int[] nums) {
        Arrays.sort(nums);
        // Test each group from the largest side down; the first group that passes has the largest sum.
        for (int i = nums.length - 1; i >= 2; i--) {
            if (nums[i - 2] + nums[i - 1] > nums[i]) return nums[i - 2] + nums[i - 1] + nums[i];
        }
        return 0;
    }
}
