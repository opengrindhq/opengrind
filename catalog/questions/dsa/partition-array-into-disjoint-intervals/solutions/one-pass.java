class Solution {
    public int partitionDisjoint(int[] nums) {
        int leftMax = nums[0];    // largest value in the left part
        int runningMax = nums[0]; // largest value seen so far, left part included
        int split = 0;
        for (int i = 1; i < nums.length; i++) {
            if (nums[i] < leftMax) {
                // This value must join the left part, so the left maximum is the largest value seen so far.
                split = i;
                leftMax = runningMax;
            } else {
                runningMax = Math.max(runningMax, nums[i]);
            }
        }
        return split + 1;
    }
}
