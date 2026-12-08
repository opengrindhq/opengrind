class Solution {
    public int[] leftRightDifference(int[] nums) {
        long total = 0;
        for (int x : nums) {
            total += x;
        }
        long leftSum = 0;
        int[] ans = new int[nums.length];
        for (int i = 0; i < nums.length; i++) {
            long rightSum = total - leftSum - nums[i];
            ans[i] = (int) Math.abs(leftSum - rightSum);
            leftSum += nums[i];
        }
        return ans;
    }
}
