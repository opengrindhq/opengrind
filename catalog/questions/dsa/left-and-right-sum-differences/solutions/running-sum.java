class Solution {
    public int[] leftRightDifference(int[] nums) {
        long total = 0;
        for (int x : nums) {
            total += x;
        }
        long leftSum = 0;
        int[] ans = new int[nums.length];
        for (int i = 0; i < nums.length; i++) {
            int x = nums[i];
            // The right sum is what remains of the total without the left sum and this number.
            long rightSum = total - leftSum - x;
            long difference = Math.abs(leftSum - rightSum);
            ans[i] = (int) difference;
            leftSum += x;
        }
        return ans;
    }
}
