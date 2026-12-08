class Solution {
    public int maxScore(int[] nums) {
        int total = 0;
        int smallest = Integer.MAX_VALUE;
        for (int x : nums) {
            total += x;
            smallest = Math.min(smallest, x);
        }
        if (nums.length % 2 == 1) {
            return total - smallest;
        }
        int bestPair = nums[0] + nums[1];
        for (int i = 1; i + 1 < nums.length; i++) {
            bestPair = Math.min(bestPair, nums[i] + nums[i + 1]);
        }
        return total - bestPair;
    }
}
