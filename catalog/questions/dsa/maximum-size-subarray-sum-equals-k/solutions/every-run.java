class Solution {
    public int longestSubarrayWithSum(int[] nums, int k) {
        int best = 0;
        for (int start = 0; start < nums.length; start++) {
            long total = 0;
            for (int end = start; end < nums.length; end++) {
                total += nums[end];  // the sum of the run from start to end
                if (total == k) {
                    int length = end - start + 1;
                    best = Math.max(best, length);
                }
            }
        }
        return best;
    }
}
