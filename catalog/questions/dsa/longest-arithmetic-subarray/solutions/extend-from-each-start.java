class Solution {
    public int longestArithmeticSubarray(int[] nums) {
        int best = 0;
        int n = nums.length;
        for (int start = 0; start < n - 1; start++) {
            int step = nums[start + 1] - nums[start];
            int end = start + 2;
            while (end < n && nums[end] - nums[end - 1] == step) {
                end++;
            }
            int length = end - start; // the value at end is the first one left out
            best = Math.max(best, length);
        }
        return best;
    }
}
